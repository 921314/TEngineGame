using Fantasy;
using Fantasy.Async;
using Fantasy.Helper;
using Fantasy.Network.Interface;

namespace System;

public sealed class C2M_WalkHandler : Roaming<MapObjectComponent, C2M_Walk>
{
    protected override async FTask Run(MapObjectComponent player, C2M_Walk message)
    {
        if (player == null || player.IsDisposed || player.Dead)
        {
            return;
        }

        if (MapWorldHelper.TryMove(player, (byte)message.Direction, false, out _, out _))
        {
            MapPushHelper.PushObjectWalk(player);
            MapGateSyncHelper.NotifyPlayerState(player);
        }

        await FTask.CompletedTask;
    }
}

public sealed class C2M_RunHandler : Roaming<MapObjectComponent, C2M_Run>
{
    protected override async FTask Run(MapObjectComponent player, C2M_Run message)
    {
        if (player == null || player.IsDisposed || player.Dead)
        {
            return;
        }

        if (MapWorldHelper.TryMove(player, (byte)message.Direction, true, out _, out _))
        {
            MapPushHelper.PushObjectRun(player);
            MapGateSyncHelper.NotifyPlayerState(player);
        }

        await FTask.CompletedTask;
    }
}

public sealed class C2M_TurnHandler : Roaming<MapObjectComponent, C2M_Turn>
{
    protected override async FTask Run(MapObjectComponent player, C2M_Turn message)
    {
        if (player == null || player.IsDisposed || player.Dead)
        {
            return;
        }

        if (MapWorldHelper.TryTurn(player, (byte)message.Direction))
        {
            MapPushHelper.PushObjectTurn(player);
        }

        await FTask.CompletedTask;
    }
}

public sealed class C2M_AttackHandler : Roaming<MapObjectComponent, C2M_Attack>
{
    protected override async FTask Run(MapObjectComponent player, C2M_Attack message)
    {
        if (player == null || player.IsDisposed || player.Dead)
        {
            return;
        }

        var now = TimeHelper.Now;
        var world = player.Scene.GetComponent<MapWorldComponent>();

        if (message.SpellId > 0)
        {
            MapSkillHelper.TryCastSkill(world, player, (int)message.SpellId, (byte)message.Direction);
            await FTask.CompletedTask;
            return;
        }

        if (now - player.LastAttackTime < 800)
        {
            return;
        }

        player.LastAttackTime = now;
        player.Direction = (byte)message.Direction;
        MapPushHelper.PushObjectAttack(player, message.SpellId);

        var target = MapWorldHelper.FindAttackTarget(world, player);
        if (target == null)
        {
            return;
        }

        var damage = MapWorldHelper.RollDamage(world, player, target);
        MapWorldHelper.ApplyDamage(world, target, player, damage);
        MapPushHelper.PushObjectStruck(target, player.ObjectId, player.Direction, target.Hp);
        if (target.Dead)
        {
            if (target.ObjectType == MapObjectType.Monster)
            {
                MapPushHelper.PushObjectDied(target);
            }
            else if (target.ObjectType == MapObjectType.Player)
            {
                MapWorldHelper.HandlePlayerDeath(world, target);
            }
        }

        await FTask.CompletedTask;
    }
}

public sealed class C2M_PickupItemHandler : Roaming<MapObjectComponent, C2M_PickupItem>
{
    protected override async FTask Run(MapObjectComponent player, C2M_PickupItem message)
    {
        if (player == null || player.IsDisposed || player.Dead)
        {
            return;
        }

        var world = player.Scene.GetComponent<MapWorldComponent>();
        if (MapWorldHelper.TryPickup(world, player, message.ObjectId))
        {
            MapPushHelper.PushInventory(player);
        }

        await FTask.CompletedTask;
    }
}

public sealed class C2M_UseItemHandler : Roaming<MapObjectComponent, C2M_UseItem>
{
    protected override async FTask Run(MapObjectComponent player, C2M_UseItem message)
    {
        if (player == null || player.IsDisposed || player.Dead)
        {
            return;
        }

        var item = player.Inventory.FirstOrDefault(i => i.UniqueId == message.UniqueId);
        if (item == null)
        {
            return;
        }

        if (item.ItemInfoId is 1 or 15 or 18)
        {
            player.Hp = Math.Min(player.MaxHp, player.Hp + 30);
        }
        else if (item.ItemInfoId is 2 or 16 or 19)
        {
            player.Mp = Math.Min(player.MaxMp, player.Mp + 30);
        }
        else if (item.ItemInfoId == 20)
        {
            var world = player.Scene.GetComponent<MapWorldComponent>();
            var nextMap = player.MapId % GameConfigData.Maps.Count + 1;
            MapWorldHelper.TryTeleport(world, player, nextMap);
        }

        item.Count--;
        if (item.Count <= 0)
        {
            player.Inventory.Remove(item);
        }

        MapPushHelper.PushInventory(player);
        MapPushHelper.PushToPlayer(player, new G2C_UserInfo { Self = MapWorldHelper.ToObjectData(player) });
        await FTask.CompletedTask;
    }
}

public sealed class C2M_EquipItemHandler : Roaming<MapObjectComponent, C2M_EquipItem>
{
    protected override async FTask Run(MapObjectComponent player, C2M_EquipItem message)
    {
        if (player == null || player.IsDisposed || player.Dead)
        {
            return;
        }

        var item = player.Inventory.FirstOrDefault(i => i.UniqueId == message.UniqueId);
        if (item == null || !GameConfigData.Items.TryGetValue(item.ItemInfoId, out var config) || config.Type is not (1 or 2))
        {
            return;
        }

        var slot = (int)message.Slot;
        if (player.Equipment.TryGetValue(slot, out var oldItem))
        {
            oldItem.Slot = player.Inventory.Count;
            player.Inventory.Add(oldItem);
        }

        player.Equipment[slot] = item;
        player.Inventory.Remove(item);
        MapWorldHelper.RecalculateCombatStats(player);
        MapPushHelper.PushInventory(player);
        MapPushHelper.PushToPlayer(player, new G2C_UserInfo { Self = MapWorldHelper.ToObjectData(player) });
        await FTask.CompletedTask;
    }
}

public sealed class G2M_PlayerEnterHandler : Roaming<MapObjectComponent, G2M_PlayerEnter>
{
    protected override async FTask Run(MapObjectComponent player, G2M_PlayerEnter message)
    {
        await FTask.CompletedTask;
    }
}

public sealed class C2M_GroupInviteHandler : RoamingRPC<MapObjectComponent, C2M_GroupInvite, M2C_GroupInviteResponse>
{
    protected override async FTask Run(MapObjectComponent player, C2M_GroupInvite request, M2C_GroupInviteResponse response, Action reply)
    {
        if (player == null || player.IsDisposed)
        {
            response.ErrorCode = 1;
            return;
        }

        var world = player.Scene.GetComponent<MapWorldComponent>();
        response.GroupId = MapWorldHelper.TryCreateGroup(world, player, request.TargetCharacterId);
        response.ErrorCode = response.GroupId == 0 ? 2u : 0u;
        await FTask.CompletedTask;
    }
}

public sealed class C2M_GuildCreateHandler : RoamingRPC<MapObjectComponent, C2M_GuildCreate, M2C_GuildCreateResponse>
{
    protected override async FTask Run(MapObjectComponent player, C2M_GuildCreate request, M2C_GuildCreateResponse response, Action reply)
    {
        if (player == null || player.IsDisposed)
        {
            response.ErrorCode = 1;
            return;
        }

        var world = player.Scene.GetComponent<MapWorldComponent>();
        response.GuildId = MapWorldHelper.TryCreateGuild(world, player, request.GuildName);
        response.GuildName = request.GuildName;
        response.ErrorCode = response.GuildId == 0 ? 2u : 0u;
        await FTask.CompletedTask;
    }
}
