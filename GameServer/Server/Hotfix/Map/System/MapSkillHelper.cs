using Fantasy;
using Fantasy.Entitas;
using Fantasy.Helper;

namespace System;

internal static class MapSkillHelper
{
    internal static void AutoLearnSkills(MapObjectComponent player)
    {
        foreach (var skill in GameConfigData.Skills.Values)
        {
            if (skill.Class != player.Class || player.Level < skill.Level)
            {
                continue;
            }

            player.LearnedSkills.TryAdd(skill.Id, 1);
        }
    }

    internal static bool HasSkill(MapObjectComponent player, int skillId)
        => player.LearnedSkills.ContainsKey(skillId);

    internal static bool TryCastSkill(MapWorldComponent world, MapObjectComponent player, int spellId, byte direction)
    {
        if (!GameConfigData.Skills.TryGetValue(spellId, out var config))
        {
            return false;
        }

        if (!HasSkill(player, spellId) || config.Class != player.Class)
        {
            return false;
        }

        if (config.MpCost > 0 && player.Mp < config.MpCost)
        {
            return false;
        }

        var now = TimeHelper.Now;
        if (player.SkillCooldowns.TryGetValue(spellId, out var lastCast) && now - lastCast < config.Delay)
        {
            return false;
        }

        if (config.MpCost > 0)
        {
            player.Mp -= config.MpCost;
        }

        player.SkillCooldowns[spellId] = now;
        player.LastAttackTime = now;
        player.Direction = direction;
        MapPushHelper.PushObjectAttack(player, (uint)spellId);

        switch (spellId)
        {
            case 3:
                CastThrust(world, player, config);
                break;
            case 4:
            case 5:
                CastSingleMagic(world, player, config);
                break;
            case 6:
                CastAreaMagic(world, player, config);
                break;
            case 7:
                CastHeal(player, config);
                break;
            case 9:
                CastPoison(world, player, config);
                break;
            case 10:
                CastSummonSkeleton(world, player);
                break;
            default:
                return false;
        }

        MapPushHelper.PushToPlayer(player, new G2C_UserInfo { Self = MapWorldHelper.ToObjectData(player) });
        return true;
    }

    internal static int GetMeleeBonus(MapObjectComponent player)
    {
        var bonus = 0;
        if (HasSkill(player, 2))
        {
            bonus += GameConfigData.Skills[2].Power;
        }

        return bonus;
    }

    internal static void PushSkillList(MapObjectComponent player)
    {
        var msg = new G2C_SkillList();
        foreach (var pair in player.LearnedSkills)
        {
            msg.Skills.Add(new SkillInfoData
            {
                SkillId = (uint)pair.Key,
                Level = pair.Value,
            });
        }

        MapPushHelper.PushToPlayer(player, msg);
    }

    private static void CastThrust(MapWorldComponent world, MapObjectComponent player, SkillConfig config)
    {
        foreach (var target in MapWorldHelper.GetLineTargets(world, player, config.Range))
        {
            ApplySkillDamage(world, player, target, config.Power + GetMeleeBonus(player), useMagic: false);
        }
    }

    private static void CastSingleMagic(MapWorldComponent world, MapObjectComponent player, SkillConfig config)
    {
        var target = MapWorldHelper.FindTargetInRange(world, player, config.Range);
        if (target == null)
        {
            return;
        }

        ApplySkillDamage(world, player, target, config.Power, useMagic: true);
    }

    private static void CastAreaMagic(MapWorldComponent world, MapObjectComponent player, SkillConfig config)
    {
        foreach (var target in MapWorldHelper.GetAreaTargets(world, player, player.PosX, player.PosY, config.Range))
        {
            ApplySkillDamage(world, player, target, config.Power, useMagic: true);
        }
    }

    private static void CastHeal(MapObjectComponent player, SkillConfig config)
    {
        player.Hp = Math.Min(player.MaxHp, player.Hp + config.Power + player.Level * 2);
    }

    private static void CastPoison(MapWorldComponent world, MapObjectComponent player, SkillConfig config)
    {
        var target = MapWorldHelper.FindTargetInRange(world, player, config.Range);
        if (target == null)
        {
            return;
        }

        ApplySkillDamage(world, player, target, config.Power, useMagic: true);
        ApplySkillDamage(world, player, target, config.Power / 2, useMagic: true);
    }

    private static void CastSummonSkeleton(MapWorldComponent world, MapObjectComponent player)
    {
        if (!world.Maps.TryGetValue(player.MapId, out var map))
        {
            return;
        }

        var (dx, dy) = MapWorldHelper.DirectionToDelta(player.Direction);
        var x = player.PosX + dx;
        var y = player.PosY + dy;
        if (!MapWorldHelper.IsWalkable(map, x, y))
        {
            x = player.PosX;
            y = player.PosY;
        }

        var pet = Entity.Create<MapObjectComponent>(world.Scene, true, false);
        pet.ObjectId = ++world.NextObjectId;
        pet.ObjectType = MapObjectType.Monster;
        pet.MonsterInfoId = 3;
        pet.Name = $"{player.Name}的骷髅";
        pet.MapId = player.MapId;
        pet.PosX = x;
        pet.PosY = y;
        pet.Level = player.Level;
        pet.Hp = pet.MaxHp = 80 + player.Level * 5;
        pet.MinDc = 3 + player.Level / 2;
        pet.MaxDc = 8 + player.Level;
        pet.MinAc = 2;
        pet.MaxAc = 5;
        world.Objects[pet.ObjectId] = pet;
        map.MonsterObjectIds.Add(pet.ObjectId);
        MapPushHelper.BroadcastObjectAppear(world, pet);
    }

    private static void ApplySkillDamage(
        MapWorldComponent world, MapObjectComponent player, MapObjectComponent target, int power, bool useMagic)
    {
        var damage = useMagic
            ? MapWorldHelper.RollMagicDamage(world, player, target, power)
            : MapWorldHelper.RollDamage(world, player, target) + power;
        MapWorldHelper.ApplyDamage(world, target, player, damage);
        MapPushHelper.PushObjectStruck(target, player.ObjectId, player.Direction, target.Hp);
        if (!target.Dead)
        {
            return;
        }

        if (target.ObjectType == MapObjectType.Monster)
        {
            MapPushHelper.PushObjectDied(target);
        }
        else if (target.ObjectType == MapObjectType.Player)
        {
            MapWorldHelper.HandlePlayerDeath(world, target);
        }
    }
}
