using Fantasy;
using Fantasy.Async;
using Fantasy.Entitas;
using Fantasy.Helper;
using Fantasy.Network.Interface;
using Fantasy.Network.Roaming;
using Fantasy.Platform.Net;

namespace System;

internal static class MapWorldHelper
{
    private const int ViewRange = 16;
    private const int InventorySize = 40;

    internal static void Initialize(this MapWorldComponent world)
    {
        foreach (var mapConfig in GameConfigData.Maps.Values)
        {
            var collision = MapReader.Load(mapConfig.FileName, mapConfig.Width, mapConfig.Height);
            var map = Entity.Create<MapInstanceComponent>(world.Scene, true, false);
            map.MapId = mapConfig.Id;
            map.Width = collision.Width;
            map.Height = collision.Height;
            map.Walkable = collision.Walkable;
            map.CollisionLoadedFromFile = collision.LoadedFromFile;

            AddMonsterSpawns(map, mapConfig.Id);
            world.Maps[mapConfig.Id] = map;
        }
    }

    internal static async FTask Update(this MapWorldComponent world)
    {
        var now = TimeHelper.Now;
        foreach (var monsterId in world.Objects.Values
                     .Where(o => o.ObjectType == MapObjectType.Monster && o.Dead && now >= o.RespawnTime)
                     .Select(o => o.ObjectId)
                     .ToList())
        {
            if (world.Objects.TryGetValue(monsterId, out var monster))
            {
                RespawnMonster(world, monster);
            }
        }

        foreach (var monster in world.Objects.Values.Where(o => o.ObjectType == MapObjectType.Monster && !o.Dead))
        {
            await ProcessMonsterAi(world, monster, now);
        }

        await FTask.CompletedTask;
    }

    internal static void RegisterPlayer(MapWorldComponent world, MapObjectComponent player, PlayerEnterMapArgs args)
    {
        if (world.CharacterObjectIds.TryGetValue(args.CharacterId, out var existingId) &&
            world.Objects.TryGetValue(existingId, out var existing) && existing != player)
        {
            existing.Dispose();
            world.Objects.Remove(existingId);
        }

        if (!world.Maps.TryGetValue(args.MapId, out var map))
        {
            return;
        }

        player.ObjectId = ++world.NextObjectId;
        player.ObjectType = MapObjectType.Player;
        player.Name = args.CharacterName;
        player.MapId = args.MapId;
        player.Direction = args.Direction;
        player.Level = args.Level;
        player.Hp = args.Hp;
        player.MaxHp = args.MaxHp;
        player.Mp = args.Mp;
        player.MaxMp = args.MaxMp;
        player.CharacterId = args.CharacterId;
        player.AccountId = args.AccountId;
        player.Class = args.Class;

        if (GameConfigData.Maps.TryGetValue(args.MapId, out var mapConfig))
        {
            var collision = new MapCollisionData
            {
                Width = map.Width,
                Height = map.Height,
                Walkable = map.Walkable,
            };
            var (spawnX, spawnY) = MapReader.ResolveSpawnPosition(
                collision, args.PosX, args.PosY, mapConfig.SafeZoneX, mapConfig.SafeZoneY);
            player.PosX = spawnX;
            player.PosY = spawnY;
        }
        else
        {
            player.PosX = args.PosX;
            player.PosY = args.PosY;
        }

        world.Objects[player.ObjectId] = player;
        world.CharacterObjectIds[args.CharacterId] = player.ObjectId;
        map.PlayerObjectIds.Add(player.ObjectId);
    }

    internal static void RecalculateCombatStats(MapObjectComponent player)
    {
        player.MinDc = 2 + player.Level;
        player.MaxDc = 5 + player.Level;
        player.MinAc = 1;
        player.MaxAc = 3 + player.Level / 2;
        player.MinMc = player.Class == 1 ? 2 + player.Level / 2 : 0;
        player.MaxMc = player.Class == 1 ? 5 + player.Level : 0;
        player.MinSc = player.Class == 2 ? 2 + player.Level / 2 : 0;
        player.MaxSc = player.Class == 2 ? 5 + player.Level : 0;
        player.MaxHp = GetBaseMaxHp(player.Class, player.Level);
        player.MaxMp = GetBaseMaxMp(player.Class, player.Level);

        foreach (var equip in player.Equipment.Values)
        {
            if (!GameConfigData.Items.TryGetValue(equip.ItemInfoId, out var config))
            {
                continue;
            }

            player.MinDc += config.MinDc;
            player.MaxDc += config.MaxDc;
            player.MinAc += config.MinAc;
            player.MaxAc += config.MaxAc;
            player.MinMc += config.MinMc;
            player.MaxMc += config.MaxMc;
            player.MinSc += config.MinSc;
            player.MaxSc += config.MaxSc;
            if (config.Type == 2)
            {
                player.MaxHp += config.MinAc + config.MaxAc;
            }
        }

        if (MapSkillHelper.HasSkill(player, 8))
        {
            player.MinDc += player.MinSc;
            player.MaxDc += player.MaxSc;
        }

        player.Hp = Math.Min(player.Hp, player.MaxHp);
        player.Mp = Math.Min(player.Mp, player.MaxMp);
    }

    internal static long GetExpRequired(ushort level) => level * 100L;

    internal static void TryAddExp(MapObjectComponent player, int exp)
    {
        if (exp <= 0)
        {
            return;
        }

        player.Exp += exp;
        var leveled = false;
        while (player.Level < 99 && player.Exp >= GetExpRequired(player.Level))
        {
            player.Exp -= (int)GetExpRequired(player.Level);
            player.Level++;
            leveled = true;
        }

        if (!leveled)
        {
            return;
        }

        RecalculateCombatStats(player);
        player.Hp = player.MaxHp;
        player.Mp = player.MaxMp;
        MapSkillHelper.AutoLearnSkills(player);
        MapSkillHelper.PushSkillList(player);
        MapPushHelper.PushToPlayer(player, new G2C_UserInfo { Self = ToObjectData(player) });
    }

    internal static MapObjectComponent? FindAttackTarget(MapWorldComponent world, MapObjectComponent attacker)
    {
        var (dx, dy) = DirectionToDelta(attacker.Direction);
        var frontX = attacker.PosX + dx;
        var frontY = attacker.PosY + dy;

        MapObjectComponent? frontTarget = null;
        MapObjectComponent? nearest = null;
        var nearestDist = int.MaxValue;

        foreach (var obj in world.Objects.Values)
        {
            if (obj.ObjectId == attacker.ObjectId || obj.MapId != attacker.MapId || obj.Dead)
            {
                continue;
            }

            if (obj.ObjectType is not (MapObjectType.Monster or MapObjectType.Player))
            {
                continue;
            }

            var dist = Math.Abs(obj.PosX - attacker.PosX) + Math.Abs(obj.PosY - attacker.PosY);
            if (dist > 1)
            {
                continue;
            }

            if (obj.PosX == frontX && obj.PosY == frontY)
            {
                frontTarget = obj;
                break;
            }

            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = obj;
            }
        }

        return frontTarget ?? nearest;
    }

    internal static void TryRespawnPlayer(MapWorldComponent world, MapObjectComponent player)
    {
        if (!player.Dead)
        {
            return;
        }

        var mapId = player.MapId;
        if (!GameConfigData.Maps.TryGetValue(mapId, out var mapConfig))
        {
            mapId = 1;
            mapConfig = GameConfigData.Maps[1];
        }

        if (!world.Maps.TryGetValue(mapId, out var map))
        {
            return;
        }

        player.Dead = false;
        player.MapId = mapId;
        var collision = new MapCollisionData
        {
            Width = map.Width,
            Height = map.Height,
            Walkable = map.Walkable,
        };
        var (spawnX, spawnY) = MapReader.ResolveSpawnPosition(
            collision, mapConfig.SafeZoneX, mapConfig.SafeZoneY, mapConfig.SafeZoneX, mapConfig.SafeZoneY);
        player.PosX = spawnX;
        player.PosY = spawnY;
        RecalculateCombatStats(player);
        player.Hp = Math.Max(1, player.MaxHp / 2);
        player.Mp = Math.Max(1, player.MaxMp / 2);

        MapPushHelper.BroadcastObjectAppear(world, player);
        MapPushHelper.PushToPlayer(player, new G2C_UserInfo { Self = ToObjectData(player) });
    }

    internal static void HandlePlayerDeath(MapWorldComponent world, MapObjectComponent player)
    {
        if (!player.Dead)
        {
            return;
        }

        MapPushHelper.PushObjectDied(player);
        TryRespawnPlayer(world, player);
    }

    internal static MapObjectComponent? SpawnPlayer(MapWorldComponent world, PlayerEnterMapArgs args)
    {
        if (!world.Maps.TryGetValue(args.MapId, out _))
        {
            return null;
        }

        var player = Entity.Create<MapObjectComponent>(world.Scene, true, false);
        RegisterPlayer(world, player, args);
        return player;
    }

    internal static bool TryMove(MapObjectComponent obj, byte direction, bool run, out int newX, out int newY)
    {
        newX = obj.PosX;
        newY = obj.PosY;
        var world = obj.Scene.GetComponent<MapWorldComponent>();
        if (!world.Maps.TryGetValue(obj.MapId, out var map))
        {
            return false;
        }

        if (obj.ObjectType == MapObjectType.Player)
        {
            var now = TimeHelper.Now;
            var minInterval = run ? 300 : 200;
            if (now - obj.LastMoveTime < minInterval)
            {
                return false;
            }
        }

        var (dx, dy) = DirectionToDelta(direction);
        var steps = run ? 2 : 1;
        for (var step = 1; step <= steps; step++)
        {
            var cx = obj.PosX + dx * step;
            var cy = obj.PosY + dy * step;
            if (!IsWalkable(map, cx, cy) || IsCellOccupied(world, obj, cx, cy))
            {
                return false;
            }
        }

        newX = obj.PosX + dx * steps;
        newY = obj.PosY + dy * steps;
        obj.PosX = newX;
        obj.PosY = newY;
        obj.Direction = direction;
        obj.LastMoveTime = TimeHelper.Now;
        return true;
    }

    internal static void RemovePlayerFromWorld(MapWorldComponent world, MapObjectComponent player)
    {
        if (world.Maps.TryGetValue(player.MapId, out var map))
        {
            map.PlayerObjectIds.Remove(player.ObjectId);
        }

        foreach (var viewerId in GetNearbyObjectIds(world, player).ToList())
        {
            if (world.Objects.TryGetValue(viewerId, out var viewer) &&
                viewer.ObjectType == MapObjectType.Player &&
                viewer.ObjectId != player.ObjectId)
            {
                MapPushHelper.PushObjectRemove(world, viewer, player.ObjectId);
            }
        }

        world.CharacterObjectIds.Remove(player.CharacterId);
        world.Objects.Remove(player.ObjectId);
    }

    internal static bool TryTurn(MapObjectComponent obj, byte direction)
    {
        obj.Direction = direction;
        return true;
    }

    internal static void BroadcastAround(MapWorldComponent world, MapObjectComponent source, IMessage message)
    {
        foreach (var targetId in GetNearbyObjectIds(world, source))
        {
            if (!world.Objects.TryGetValue(targetId, out var target) || target.ObjectType != MapObjectType.Player)
            {
                continue;
            }

            if (world.CharacterObjectIds.Values.Contains(targetId))
            {
                // push via terminus in handler layer
            }
        }
    }

    internal static IEnumerable<uint> GetNearbyObjectIds(MapWorldComponent world, MapObjectComponent source)
    {
        foreach (var pair in world.Objects)
        {
            if (pair.Value.MapId != source.MapId)
            {
                continue;
            }

            if (Math.Abs(pair.Value.PosX - source.PosX) <= ViewRange &&
                Math.Abs(pair.Value.PosY - source.PosY) <= ViewRange)
            {
                yield return pair.Key;
            }
        }
    }

    internal static MapObjectData ToObjectData(MapObjectComponent obj)
        => new()
        {
            ObjectId = obj.ObjectId,
            ObjectType = (uint)obj.ObjectType,
            Name = obj.Name,
            MapId = (uint)obj.MapId,
            PosX = obj.PosX,
            PosY = obj.PosY,
            Direction = obj.Direction,
            Level = obj.Level,
            Hp = (uint)Math.Max(0, obj.Hp),
            MaxHp = (uint)obj.MaxHp,
            MonsterInfoId = (uint)obj.MonsterInfoId,
            CharClass = obj.Class,
        };

    internal static int RollDamage(MapWorldComponent world, MapObjectComponent attacker, MapObjectComponent target)
    {
        var min = attacker.MinDc;
        var max = Math.Max(min, attacker.MaxDc);
        var raw = world.Random.Next(min, max + 1);
        if (attacker.ObjectType == MapObjectType.Player)
        {
            raw += MapSkillHelper.GetMeleeBonus(attacker);
        }

        var defense = world.Random.Next(target.MinAc, target.MaxAc + 1);
        return Math.Max(1, raw - defense / 2);
    }

    internal static int RollMagicDamage(MapWorldComponent world, MapObjectComponent caster, MapObjectComponent target, int power)
    {
        var mc = caster.MaxMc > 0 ? world.Random.Next(caster.MinMc, caster.MaxMc + 1) : 0;
        var sc = caster.MaxSc > 0 ? world.Random.Next(caster.MinSc, caster.MaxSc + 1) : 0;
        var raw = Math.Max(mc, sc) + power + caster.Level;
        var defense = world.Random.Next(target.MinAc, target.MaxAc + 1);
        return Math.Max(1, raw - defense / 2);
    }

    internal static MapObjectComponent? FindTargetInRange(MapWorldComponent world, MapObjectComponent caster, int range)
    {
        MapObjectComponent? best = null;
        var bestDist = int.MaxValue;
        foreach (var obj in world.Objects.Values)
        {
            if (obj.ObjectId == caster.ObjectId || obj.MapId != caster.MapId || obj.Dead)
            {
                continue;
            }

            if (obj.ObjectType != MapObjectType.Monster)
            {
                continue;
            }

            var dist = Math.Abs(obj.PosX - caster.PosX) + Math.Abs(obj.PosY - caster.PosY);
            if (dist > range || dist >= bestDist)
            {
                continue;
            }

            bestDist = dist;
            best = obj;
        }

        return best;
    }

    internal static IEnumerable<MapObjectComponent> GetLineTargets(MapWorldComponent world, MapObjectComponent caster, int length)
    {
        var (dx, dy) = DirectionToDelta(caster.Direction);
        for (var step = 1; step <= length; step++)
        {
            var x = caster.PosX + dx * step;
            var y = caster.PosY + dy * step;
            foreach (var obj in world.Objects.Values)
            {
                if (obj.MapId != caster.MapId || obj.Dead || obj.ObjectType != MapObjectType.Monster)
                {
                    continue;
                }

                if (obj.PosX == x && obj.PosY == y)
                {
                    yield return obj;
                }
            }
        }
    }

    internal static IEnumerable<MapObjectComponent> GetAreaTargets(
        MapWorldComponent world, MapObjectComponent caster, int centerX, int centerY, int radius)
    {
        foreach (var obj in world.Objects.Values)
        {
            if (obj.ObjectId == caster.ObjectId || obj.MapId != caster.MapId || obj.Dead)
            {
                continue;
            }

            if (obj.ObjectType != MapObjectType.Monster)
            {
                continue;
            }

            if (Math.Abs(obj.PosX - centerX) + Math.Abs(obj.PosY - centerY) <= radius)
            {
                yield return obj;
            }
        }
    }

    internal static void ApplyDamage(MapWorldComponent world, MapObjectComponent target, MapObjectComponent? attacker, int damage)
    {
        target.Hp = Math.Max(0, target.Hp - damage);
        if (target.Hp > 0)
        {
            return;
        }

        target.Dead = true;
        target.Hp = 0;
        if (target.ObjectType == MapObjectType.Monster)
        {
            DropLoot(world, target);
            target.RespawnTime = TimeHelper.Now + 10000;
            if (attacker?.ObjectType == MapObjectType.Player)
            {
                var exp = GameConfigData.Monsters.TryGetValue(target.MonsterInfoId, out var m) ? m.Exp : 10;
                TryAddExp(attacker, exp);
            }
        }
    }

    internal static void DropLoot(MapWorldComponent world, MapObjectComponent monster)
    {
        var drops = GameConfigData.GetDropsByMonster(monster.MonsterInfoId);
        foreach (var drop in drops)
        {
            if (world.Random.Next(100) >= drop.Rate)
            {
                continue;
            }

            if (!GameConfigData.Items.TryGetValue(drop.ItemId, out var itemConfig))
            {
                continue;
            }

            var count = world.Random.Next(drop.MinCount, drop.MaxCount + 1);
            var item = Entity.Create<MapObjectComponent>(world.Scene, true, false);
            item.ObjectId = ++world.NextObjectId;
            item.ObjectType = MapObjectType.Item;
            item.Name = itemConfig.Name;
            item.MapId = monster.MapId;
            item.PosX = monster.PosX;
            item.PosY = monster.PosY;
            item.DropItemInfoId = drop.ItemId;
            item.DropCount = count;
            world.Objects[item.ObjectId] = item;
            MapPushHelper.BroadcastObjectAppear(world, item);
        }
    }

    internal static bool TryAddItemToInventory(MapObjectComponent player, int itemInfoId, int count)
    {
        if (!GameConfigData.Items.TryGetValue(itemInfoId, out var config))
        {
            return false;
        }

        if (itemInfoId == 17)
        {
            player.Gold += count;
            return true;
        }

        if (config.StackSize > 1)
        {
            var existing = player.Inventory.FirstOrDefault(i =>
                i.ItemInfoId == itemInfoId && i.Count < config.StackSize);
            if (existing != null)
            {
                var canAdd = Math.Min(count, config.StackSize - existing.Count);
                existing.Count += canAdd;
                count -= canAdd;
            }
        }

        while (count > 0 && player.Inventory.Count < InventorySize)
        {
            var stack = Math.Min(count, Math.Max(1, config.StackSize));
            player.Inventory.Add(new ItemStackData
            {
                UniqueId = TimeHelper.Now + player.Inventory.Count + itemInfoId,
                ItemInfoId = itemInfoId,
                Count = stack,
                Slot = player.Inventory.Count,
            });
            count -= stack;
        }

        return count <= 0;
    }

    internal static bool TryPickup(MapWorldComponent world, MapObjectComponent player, uint itemObjectId)
    {
        if (!world.Objects.TryGetValue(itemObjectId, out var item) ||
            item.ObjectType != MapObjectType.Item ||
            item.MapId != player.MapId ||
            Math.Abs(item.PosX - player.PosX) > 1 ||
            Math.Abs(item.PosY - player.PosY) > 1)
        {
            return false;
        }

        if (player.Inventory.Count >= InventorySize && item.DropItemInfoId != 17)
        {
            return false;
        }

        if (!TryAddItemToInventory(player, item.DropItemInfoId, item.DropCount))
        {
            return false;
        }

        item.Dispose();
        world.Objects.Remove(itemObjectId);
        return true;
    }

    internal static bool TryTeleport(MapWorldComponent world, MapObjectComponent player, int targetMapId)
    {
        if (!GameConfigData.Maps.TryGetValue(targetMapId, out var mapConfig) ||
            !world.Maps.ContainsKey(targetMapId))
        {
            return false;
        }

        player.MapId = targetMapId;
        player.PosX = mapConfig.SafeZoneX;
        player.PosY = mapConfig.SafeZoneY;
        MapPushHelper.PushToPlayer(player, new G2C_MapInfo
        {
            MapId = (uint)targetMapId,
            MapName = mapConfig.Name,
            Width = (uint)mapConfig.Width,
            Height = (uint)mapConfig.Height,
            FileName = mapConfig.FileName,
        });
        MapPushHelper.SendInitialView(world, player);
        return true;
    }

    internal static uint TryCreateGroup(MapWorldComponent world, MapObjectComponent leader, long targetCharacterId)
    {
        var target = world.Objects.Values.FirstOrDefault(o =>
            o.ObjectType == MapObjectType.Player && o.CharacterId == targetCharacterId);
        if (target == null)
        {
            return 0;
        }

        var groupId = world.NextGroupId++;
        var group = new GroupData
        {
            GroupId = groupId,
            LeaderCharacterId = leader.CharacterId,
        };
        group.MemberCharacterIds.Add(leader.CharacterId);
        group.MemberCharacterIds.Add(target.CharacterId);
        world.Groups[groupId] = group;
        leader.GroupId = groupId;
        target.GroupId = groupId;
        PushGroupUpdate(world, group);
        MapGateSyncHelper.NotifyGroupState(world, group);
        return groupId;
    }

    internal static long TryCreateGuild(MapWorldComponent world, MapObjectComponent leader, string guildName)
    {
        if (string.IsNullOrWhiteSpace(guildName))
        {
            return 0;
        }

        var guildId = world.NextGuildId++;
        var guild = new GuildData
        {
            GuildId = guildId,
            GuildName = guildName,
            LeaderCharacterId = leader.CharacterId,
        };
        guild.MemberCharacterIds.Add(leader.CharacterId);
        world.Guilds[guildId] = guild;
        leader.GuildId = guildId;
        PushGuildInfo(world, guild);
        return guildId;
    }

    private static void PushGroupUpdate(MapWorldComponent world, GroupData group)
    {
        var msg = new G2C_GroupUpdate { GroupId = group.GroupId, LeaderId = group.LeaderCharacterId };
        foreach (var memberId in group.MemberCharacterIds)
        {
            var member = world.Objects.Values.FirstOrDefault(o => o.CharacterId == memberId);
            if (member != null)
            {
                msg.Members.Add(new GroupMemberData
                {
                    CharacterId = member.CharacterId,
                    Name = member.Name,
                    Level = member.Level,
                    Hp = (uint)member.Hp,
                    MaxHp = (uint)member.MaxHp,
                });
                MapPushHelper.PushToPlayer(member, msg);
            }
        }
    }

    internal static void PushGuildInfo(MapWorldComponent world, GuildData guild)
    {
        var msg = new G2C_GuildInfo
        {
            GuildId = guild.GuildId,
            GuildName = guild.GuildName,
            Notice = guild.Notice,
        };
        msg.Members.AddRange(guild.MemberCharacterIds.Select(id =>
            world.Objects.Values.FirstOrDefault(o => o.CharacterId == id)?.Name ?? id.ToString()));
        foreach (var memberId in guild.MemberCharacterIds)
        {
            var member = world.Objects.Values.FirstOrDefault(o => o.CharacterId == memberId);
            if (member != null)
            {
                MapPushHelper.PushToPlayer(member, msg);
            }
        }
    }

    internal static void GiveStarterItems(MapObjectComponent player)
    {
        player.Inventory.Add(new ItemStackData { UniqueId = 1, ItemInfoId = 1, Count = 5, Slot = 0 });
        player.Inventory.Add(new ItemStackData { UniqueId = 2, ItemInfoId = 2, Count = 5, Slot = 1 });
        player.Inventory.Add(new ItemStackData { UniqueId = 9, ItemInfoId = 20, Count = 1, Slot = 3 });
        if (player.Class == 0)
        {
            player.Inventory.Add(new ItemStackData { UniqueId = 3, ItemInfoId = 3, Count = 1, Slot = 2 });
            player.Equipment[0] = new ItemStackData { UniqueId = 4, ItemInfoId = 3, Count = 1, Slot = 0 };
        }
        else if (player.Class == 1)
        {
            player.Inventory.Add(new ItemStackData { UniqueId = 5, ItemInfoId = 11, Count = 1, Slot = 2 });
            player.Equipment[0] = new ItemStackData { UniqueId = 6, ItemInfoId = 11, Count = 1, Slot = 0 };
        }
        else
        {
            player.Inventory.Add(new ItemStackData { UniqueId = 7, ItemInfoId = 13, Count = 1, Slot = 2 });
            player.Equipment[0] = new ItemStackData { UniqueId = 8, ItemInfoId = 13, Count = 1, Slot = 0 };
        }

        RecalculateCombatStats(player);
    }

    private static int GetBaseMaxHp(byte classType, ushort level) => classType switch
    {
        1 => 80 + level * 5,
        2 => 90 + level * 5,
        _ => 100 + level * 5,
    };

    private static int GetBaseMaxMp(byte classType, ushort level) => classType switch
    {
        1 => 100 + level * 3,
        2 => 70 + level * 3,
        _ => 50 + level * 3,
    };

    private static void AddMonsterSpawns(MapInstanceComponent map, int mapId)
    {
        var configs = GameConfigData.Monsters.Values.Take(mapId == 1 ? 3 : 5).ToList();
        var index = 0;
        foreach (var monster in configs)
        {
            map.SpawnPoints.Add(new MonsterSpawnPoint
            {
                MonsterInfoId = monster.Id,
                PosX = 10 + index * 3,
                PosY = 10 + index * 2,
                Count = 3,
            });
            index++;
        }

        foreach (var spawn in map.SpawnPoints)
        {
            for (var i = 0; i < spawn.Count; i++)
            {
                SpawnMonsterAt(map.Scene.GetComponent<MapWorldComponent>(), map, spawn.MonsterInfoId,
                    spawn.PosX + i, spawn.PosY + i);
                spawn.Spawned++;
            }
        }
    }

    private static void SpawnMonsterAt(MapWorldComponent world, MapInstanceComponent map, int monsterInfoId, int x, int y)
    {
        if (!GameConfigData.Monsters.TryGetValue(monsterInfoId, out var config))
        {
            return;
        }

        var monster = Entity.Create<MapObjectComponent>(world.Scene, true, false);
        monster.ObjectId = ++world.NextObjectId;
        monster.ObjectType = MapObjectType.Monster;
        monster.MonsterInfoId = monsterInfoId;
        monster.Name = config.Name;
        monster.MapId = map.MapId;
        monster.PosX = x;
        monster.PosY = y;
        monster.Level = (ushort)config.Level;
        monster.Hp = monster.MaxHp = config.Hp;
        monster.MinDc = config.MinDc;
        monster.MaxDc = config.MaxDc;
        monster.MinAc = config.MinAc;
        monster.MaxAc = config.MaxAc;
        world.Objects[monster.ObjectId] = monster;
        map.MonsterObjectIds.Add(monster.ObjectId);
    }

    private static void RespawnMonster(MapWorldComponent world, MapObjectComponent monster)
    {
        monster.Dead = false;
        if (GameConfigData.Monsters.TryGetValue(monster.MonsterInfoId, out var config))
        {
            monster.Hp = monster.MaxHp = config.Hp;
        }

        MapPushHelper.BroadcastObjectAppear(world, monster);
    }

    private static async FTask ProcessMonsterAi(MapWorldComponent world, MapObjectComponent monster, long now)
    {
        if (now - monster.LastMoveTime < 1500)
        {
            return;
        }

        var target = world.Objects.Values
            .Where(o => o.ObjectType == MapObjectType.Player && o.MapId == monster.MapId && !o.Dead)
            .OrderBy(o => Math.Abs(o.PosX - monster.PosX) + Math.Abs(o.PosY - monster.PosY))
            .FirstOrDefault();

        if (target == null)
        {
            return;
        }

        var dist = Math.Abs(target.PosX - monster.PosX) + Math.Abs(target.PosY - monster.PosY);
        if (dist <= 1)
        {
            if (now - monster.LastAttackTime >= 2000)
            {
                monster.LastAttackTime = now;
                monster.Direction = CalcDirection(monster.PosX, monster.PosY, target.PosX, target.PosY);
                MapPushHelper.PushObjectAttack(monster);
                var damage = RollDamage(world, monster, target);
                ApplyDamage(world, target, monster, damage);
                MapPushHelper.PushObjectStruck(target, monster.ObjectId, monster.Direction, target.Hp);
                if (target.Dead)
                {
                    HandlePlayerDeath(world, target);
                }
            }
            return;
        }

        if (!GameConfigData.Monsters.TryGetValue(monster.MonsterInfoId, out var config) || dist > config.ViewRange)
        {
            return;
        }

        var dir = CalcDirection(monster.PosX, monster.PosY, target.PosX, target.PosY);
        if (TryMove(monster, dir, false, out var nx, out var ny))
        {
            MapPushHelper.PushObjectWalk(monster);
        }

        await FTask.CompletedTask;
    }

    private static byte CalcDirection(int fromX, int fromY, int toX, int toY)
    {
        var dx = Math.Sign(toX - fromX);
        var dy = Math.Sign(toY - fromY);
        return (dx, dy) switch
        {
            (0, -1) => 0,
            (1, -1) => 1,
            (1, 0) => 2,
            (1, 1) => 3,
            (0, 1) => 4,
            (-1, 1) => 5,
            (-1, 0) => 6,
            (-1, -1) => 7,
            _ => 0,
        };
    }

    internal static (int dx, int dy) DirectionToDelta(byte direction)
        => direction switch
        {
            0 => (0, -1),
            1 => (1, -1),
            2 => (1, 0),
            3 => (1, 1),
            4 => (0, 1),
            5 => (-1, 1),
            6 => (-1, 0),
            7 => (-1, -1),
            _ => (0, 0),
        };

    internal static bool IsWalkable(MapInstanceComponent map, int x, int y)
        => x >= 0 && y >= 0 && x < map.Width && y < map.Height && map.Walkable[x, y];

    private static bool IsCellOccupied(MapWorldComponent world, MapObjectComponent self, int x, int y)
    {
        foreach (var obj in world.Objects.Values)
        {
            if (obj.ObjectId == self.ObjectId || obj.MapId != self.MapId || obj.Dead)
            {
                continue;
            }

            if (obj.ObjectType is not (MapObjectType.Player or MapObjectType.Monster))
            {
                continue;
            }

            if (obj.PosX == x && obj.PosY == y)
            {
                return true;
            }
        }

        return false;
    }
}

internal static class MapPushHelper
{
    internal static void PushToPlayer<T>(MapObjectComponent player, T message) where T : class, IRoamingMessage
    {
        player.Send(message);
    }

    internal static void PushAround<T>(MapWorldComponent world, MapObjectComponent source, T message, bool includeSelf = true) where T : class, IRoamingMessage
    {
        foreach (var id in MapWorldHelper.GetNearbyObjectIds(world, source))
        {
            if (!includeSelf && id == source.ObjectId)
            {
                continue;
            }

            if (world.Objects.TryGetValue(id, out var obj) && obj.ObjectType == MapObjectType.Player)
            {
                PushToPlayer(obj, message);
            }
        }
    }

    internal static void PushObjectWalk(MapObjectComponent obj)
    {
        var world = obj.Scene.GetComponent<MapWorldComponent>();
        var msg = new G2C_ObjectWalk
        {
            ObjectId = obj.ObjectId,
            Direction = obj.Direction,
            PosX = obj.PosX,
            PosY = obj.PosY,
        };
        PushAround(world, obj, msg);
    }

    internal static void PushObjectRun(MapObjectComponent obj)
    {
        var world = obj.Scene.GetComponent<MapWorldComponent>();
        var msg = new G2C_ObjectRun
        {
            ObjectId = obj.ObjectId,
            Direction = obj.Direction,
            PosX = obj.PosX,
            PosY = obj.PosY,
        };
        PushAround(world, obj, msg);
    }

    internal static void PushObjectTurn(MapObjectComponent obj)
    {
        var world = obj.Scene.GetComponent<MapWorldComponent>();
        var msg = new G2C_ObjectTurn
        {
            ObjectId = obj.ObjectId,
            Direction = obj.Direction,
            PosX = obj.PosX,
            PosY = obj.PosY,
        };
        PushAround(world, obj, msg);
    }

    internal static void PushObjectAppear(MapWorldComponent world, MapObjectComponent viewer, MapObjectComponent target)
        => PushToPlayer(viewer, new G2C_ObjectAppear { ObjectData = MapWorldHelper.ToObjectData(target) });

    internal static void BroadcastObjectAppear(MapWorldComponent world, MapObjectComponent target)
    {
        foreach (var viewerId in MapWorldHelper.GetNearbyObjectIds(world, target))
        {
            if (!world.Objects.TryGetValue(viewerId, out var viewer) ||
                viewer.ObjectType != MapObjectType.Player ||
                viewer.ObjectId == target.ObjectId)
            {
                continue;
            }

            PushObjectAppear(world, viewer, target);
        }
    }

    internal static void PushObjectRemove(MapWorldComponent world, MapObjectComponent viewer, uint objectId)
        => PushToPlayer(viewer, new G2C_ObjectRemove { ObjectId = objectId });

    internal static void PushObjectAttack(MapObjectComponent obj, uint spellId = 0)
    {
        var world = obj.Scene.GetComponent<MapWorldComponent>();
        PushAround(world, obj, new G2C_ObjectAttack
        {
            ObjectId = obj.ObjectId,
            Direction = obj.Direction,
            PosX = obj.PosX,
            PosY = obj.PosY,
            SpellId = spellId,
        });
    }

    internal static void PushObjectStruck(MapObjectComponent target, uint attackerId, byte direction, int hp)
    {
        var world = target.Scene.GetComponent<MapWorldComponent>();
        PushAround(world, target, new G2C_ObjectStruck
        {
            ObjectId = target.ObjectId,
            AttackerId = attackerId,
            Direction = direction,
            Hp = (uint)Math.Max(0, hp),
        });
    }

    internal static void PushObjectDied(MapObjectComponent target)
    {
        var world = target.Scene.GetComponent<MapWorldComponent>();
        PushAround(world, target, new G2C_ObjectDied
        {
            ObjectId = target.ObjectId,
            Direction = target.Direction,
            PosX = target.PosX,
            PosY = target.PosY,
        });
    }

    internal static void PushInventory(MapObjectComponent player)
    {
        var msg = new G2C_InventoryRefresh();
        foreach (var item in player.Inventory)
        {
            msg.Items.Add(new ItemInstanceData
            {
                UniqueId = item.UniqueId,
                ItemInfoId = (uint)item.ItemInfoId,
                Count = (uint)item.Count,
                Slot = (uint)item.Slot,
                Durability = (uint)item.Durability,
            });
        }

        PushToPlayer(player, msg);
    }

    internal static void SendInitialView(MapWorldComponent world, MapObjectComponent player)
    {
        if (!GameConfigData.Maps.TryGetValue(player.MapId, out var mapConfig))
        {
            return;
        }

        PushToPlayer(player, new G2C_MapInfo
        {
            MapId = (uint)player.MapId,
            MapName = mapConfig.Name,
            Width = (uint)mapConfig.Width,
            Height = (uint)mapConfig.Height,
            FileName = mapConfig.FileName,
        });
        PushToPlayer(player, new G2C_UserInfo { Self = MapWorldHelper.ToObjectData(player) });
        PushInventory(player);

        foreach (var obj in world.Objects.Values.Where(o => o.MapId == player.MapId && o.ObjectId != player.ObjectId))
        {
            if (Math.Abs(obj.PosX - player.PosX) <= 16 && Math.Abs(obj.PosY - player.PosY) <= 16)
            {
                PushObjectAppear(world, player, obj);
            }
        }

        foreach (var otherPlayer in world.Objects.Values.Where(o =>
                     o.ObjectType == MapObjectType.Player && o.MapId == player.MapId && o.ObjectId != player.ObjectId))
        {
            if (Math.Abs(otherPlayer.PosX - player.PosX) <= 16 && Math.Abs(otherPlayer.PosY - player.PosY) <= 16)
            {
                PushObjectAppear(world, otherPlayer, player);
            }
        }
    }
}