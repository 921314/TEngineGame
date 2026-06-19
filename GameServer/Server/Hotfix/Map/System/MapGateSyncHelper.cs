using Fantasy;
using Fantasy.Platform.Net;

namespace System;

internal static class MapGateSyncHelper
{
    internal static void NotifyPlayerState(MapObjectComponent player)
    {
        if (player.ObjectType != MapObjectType.Player || player.CharacterId == 0)
        {
            return;
        }

        var gateScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Gate);
        if (gateScenes.Count == 0)
        {
            return;
        }

        var message = M2G_UpdatePlayerState.Create();
        message.CharacterId = player.CharacterId;
        message.MapId = (uint)player.MapId;
        message.PosX = player.PosX;
        message.PosY = player.PosY;
        message.Level = player.Level;
        message.GroupId = player.GroupId;
        message.GuildId = player.GuildId;
        player.Scene.Send(gateScenes[0].Address, message);
    }

    internal static void NotifyGroupState(MapWorldComponent world, GroupData group)
    {
        var gateScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Gate);
        if (gateScenes.Count == 0)
        {
            return;
        }

        var message = M2G_SyncGroupState.Create();
        message.GroupId = group.GroupId;
        message.LeaderCharacterId = group.LeaderCharacterId;
        message.MemberCharacterIds.AddRange(group.MemberCharacterIds);
        world.Scene.Send(gateScenes[0].Address, message);
    }

    internal static void NotifyGuildState(Scene scene, GuildData guild)
    {
        var gateScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Gate);
        if (gateScenes.Count == 0)
        {
            return;
        }

        var message = M2G_SyncGuildState.Create();
        message.GuildId = guild.GuildId;
        message.GuildName = guild.GuildName;
        message.Notice = guild.Notice;
        message.MemberCharacterIds.AddRange(guild.MemberCharacterIds);
        scene.Send(gateScenes[0].Address, message);
    }

    internal static void AssignGuild(Scene scene, long characterId, long guildId, string guildName)
    {
        var mapScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Map);
        if (mapScenes.Count == 0)
        {
            return;
        }

        var message = G2M_AssignGuild.Create();
        message.CharacterId = characterId;
        message.GuildId = guildId;
        message.GuildName = guildName;
        scene.Send(mapScenes[0].Address, message);
    }

    internal static void NotifyPlayerStateFromGate(Scene scene, GateSessionComponent gateSession)
    {
        var gateScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Gate);
        if (gateScenes.Count == 0)
        {
            return;
        }

        var message = M2G_UpdatePlayerState.Create();
        message.CharacterId = gateSession.CharacterId;
        message.MapId = (uint)gateSession.MapId;
        message.PosX = gateSession.PosX;
        message.PosY = gateSession.PosY;
        message.Level = gateSession.Level;
        message.GroupId = gateSession.GroupId;
        message.GuildId = gateSession.GuildId;
        scene.Send(gateScenes[0].Address, message);
    }
}
