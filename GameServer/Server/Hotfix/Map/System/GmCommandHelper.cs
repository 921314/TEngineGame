using Fantasy;
using Fantasy.Async;
using Fantasy.Entitas;
using Fantasy.Platform.Net;

namespace System;

internal static class GmCommandHelper
{
    internal static bool TryHandle(Scene scene, MapObjectComponent player, string commandLine)
    {
        if (ProgramDefine.RuntimeMode != ProcessMode.Develop)
        {
            return false;
        }

        if (!commandLine.StartsWith("@gm", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var parts = commandLine[3..].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
        {
            SendGmMessage(player, "用法: @gm help");
            return true;
        }

        var cmd = parts[0].ToLowerInvariant();
        var args = parts.Skip(1).ToArray();
        var world = player.Scene.GetComponent<MapWorldComponent>();

        switch (cmd)
        {
            case "help":
                SendGmMessage(player, "命令: level/setlevel, exp, item, gold, tp/teleport, heal, save");
                break;
            case "level":
            case "setlevel":
                if (!TryParseInt(args, 0, out var level) || level < 1 || level > 99)
                {
                    SendGmMessage(player, "用法: @gm level <1-99>");
                    break;
                }

                player.Level = (ushort)level;
                MapSkillHelper.AutoLearnSkills(player);
                MapWorldHelper.RecalculateCombatStats(player);
                player.Hp = player.MaxHp;
                player.Mp = player.MaxMp;
                MapSkillHelper.PushSkillList(player);
                MapPushHelper.PushToPlayer(player, new G2C_UserInfo { Self = MapWorldHelper.ToObjectData(player) });
                SendGmMessage(player, $"等级已设为 {level}");
                break;
            case "exp":
                if (!TryParseInt(args, 0, out var exp) || exp <= 0)
                {
                    SendGmMessage(player, "用法: @gm exp <数量>");
                    break;
                }

                MapWorldHelper.TryAddExp(player, exp);
                SendGmMessage(player, $"获得经验 {exp}，当前 Lv={player.Level}");
                break;
            case "item":
                if (!TryParseInt(args, 0, out var itemId) || !TryParseInt(args, 1, out var count) || count <= 0)
                {
                    SendGmMessage(player, "用法: @gm item <物品ID> <数量>");
                    break;
                }

                if (!MapWorldHelper.TryAddItemToInventory(player, itemId, count))
                {
                    SendGmMessage(player, "添加物品失败（背包满或物品不存在）");
                    break;
                }

                MapPushHelper.PushInventory(player);
                SendGmMessage(player, $"获得物品 {itemId} x{count}");
                break;
            case "gold":
                if (!TryParseInt(args, 0, out var gold) || gold <= 0)
                {
                    SendGmMessage(player, "用法: @gm gold <数量>");
                    break;
                }

                player.Gold += gold;
                SendGmMessage(player, $"获得金币 {gold}，当前 {player.Gold}");
                break;
            case "tp":
            case "teleport":
                if (!TryParseInt(args, 0, out var mapId) || !GameConfigData.Maps.ContainsKey(mapId))
                {
                    SendGmMessage(player, "用法: @gm tp <地图ID>");
                    break;
                }

                if (MapWorldHelper.TryTeleport(world, player, mapId))
                {
                    MapGateSyncHelper.NotifyPlayerState(player);
                    SendGmMessage(player, $"已传送到地图 {mapId}");
                }
                else
                {
                    SendGmMessage(player, "传送失败");
                }

                break;
            case "heal":
                player.Hp = player.MaxHp;
                player.Mp = player.MaxMp;
                MapPushHelper.PushToPlayer(player, new G2C_UserInfo { Self = MapWorldHelper.ToObjectData(player) });
                SendGmMessage(player, "生命与魔法已回满");
                break;
            case "save":
                CharacterSaveHelper.SaveCharacterFromPlayer(player.Scene, player).Coroutine();
                SendGmMessage(player, "存档指令已执行");
                break;
            default:
                SendGmMessage(player, $"未知命令: {cmd}，输入 @gm help");
                break;
        }

        return true;
    }

    private static void SendGmMessage(MapObjectComponent player, string text)
    {
        MapPushHelper.PushToPlayer(player, new G2C_Chat
        {
            ChatType = 4,
            Name = "GM",
            Message = text,
        });
    }

    private static bool TryParseInt(string[] args, int index, out int value)
    {
        value = 0;
        return index < args.Length && int.TryParse(args[index], out value);
    }
}
