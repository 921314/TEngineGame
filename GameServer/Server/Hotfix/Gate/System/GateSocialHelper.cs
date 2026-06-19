using System.Text.Json;
using Fantasy;
using Fantasy.Async;
using Fantasy.Entitas;
using Fantasy.Network;
using Fantasy.Network.Interface;
using Fantasy.Network.Roaming;
using Fantasy.Platform.Net;

namespace System;

internal static class GateSocialHelper
{
    private const int MaxGroupMembers = 5;
    private const int NearbyChatRange = 16;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    internal static void RegisterOnlinePlayer(GateComponent gate, Session session, GateSessionComponent gateSession)
    {
        gate.OnlineAccountSessions[gateSession.AccountId] = session.RuntimeId;
        gate.OnlineCharacterSessions[gateSession.CharacterId] = session.RuntimeId;
        gate.OnlinePlayers[gateSession.CharacterId] = ToOnlineData(session.RuntimeId, gateSession);
    }

    internal static void InitGateSession(GateSessionComponent gateSession, Character character)
    {
        gateSession.MapId = character.MapId;
        gateSession.PosX = character.PosX;
        gateSession.PosY = character.PosY;
        gateSession.Level = character.Level;
        gateSession.GuildId = character.GuildId;
    }

    internal static void UpdatePlayerState(Scene scene, M2G_UpdatePlayerState message)
    {
        var gate = scene.GetComponent<GateComponent>();
        if (!gate.OnlinePlayers.TryGetValue(message.CharacterId, out var online))
        {
            return;
        }

        online.MapId = (int)message.MapId;
        online.PosX = message.PosX;
        online.PosY = message.PosY;
        online.Level = (ushort)message.Level;
        online.GroupId = message.GroupId;
        online.GuildId = message.GuildId;
    }

    internal static void SyncGroupState(Scene scene, M2G_SyncGroupState message)
    {
        var gate = scene.GetComponent<GateComponent>();
        if (message.GroupId == 0)
        {
            return;
        }

        if (!gate.Groups.TryGetValue(message.GroupId, out var group))
        {
            group = new GroupData { GroupId = message.GroupId, LeaderCharacterId = message.LeaderCharacterId };
            gate.Groups[message.GroupId] = group;
        }

        group.LeaderCharacterId = message.LeaderCharacterId;
        group.MemberCharacterIds.Clear();
        group.MemberCharacterIds.AddRange(message.MemberCharacterIds);

        foreach (var memberId in group.MemberCharacterIds)
        {
            if (gate.OnlinePlayers.TryGetValue(memberId, out var online))
            {
                online.GroupId = message.GroupId;
            }
        }
    }

    internal static void SyncGuildState(Scene scene, M2G_SyncGuildState message)
    {
        var gate = scene.GetComponent<GateComponent>();
        if (message.GuildId == 0)
        {
            return;
        }

        if (!gate.Guilds.TryGetValue(message.GuildId, out var guild))
        {
            guild = new GuildData { GuildId = message.GuildId, GuildName = message.GuildName, Notice = message.Notice };
            gate.Guilds[message.GuildId] = guild;
        }

        guild.GuildName = message.GuildName;
        guild.Notice = message.Notice;
        guild.MemberCharacterIds.Clear();
        guild.MemberCharacterIds.AddRange(message.MemberCharacterIds);

        foreach (var memberId in guild.MemberCharacterIds)
        {
            if (gate.OnlinePlayers.TryGetValue(memberId, out var online))
            {
                online.GuildId = message.GuildId;
            }
        }
    }

    internal static void BroadcastChat(Scene scene, GateSessionComponent sender, uint chatType, string messageText)
    {
        if (string.IsNullOrWhiteSpace(messageText))
        {
            return;
        }

        var gate = scene.GetComponent<GateComponent>();
        var chat = new G2C_Chat
        {
            ChatType = chatType,
            Name = sender.CharacterName,
            Message = messageText,
        };

        foreach (var pair in gate.OnlinePlayers)
        {
            if (!ShouldReceiveChat(sender, pair.Value, chatType))
            {
                continue;
            }

            scene.Send(pair.Value.SessionRuntimeId, chat);
        }
    }

    internal static async FTask<uint> InviteGroup(Session session, GateSessionComponent gateSession, long targetCharacterId)
    {
        if (targetCharacterId == gateSession.CharacterId)
        {
            return 5001;
        }

        var scene = session.Scene;
        var gate = scene.GetComponent<GateComponent>();
        if (!gate.OnlineCharacterSessions.ContainsKey(targetCharacterId))
        {
            return 5002;
        }

        if (!session.TryGetRoaming(out var roaming))
        {
            return 5003;
        }

        var request = C2M_GroupInvite.Create();
        request.TargetCharacterId = targetCharacterId;
        var response = (M2C_GroupInviteResponse)await roaming.Call(RoamingType.MapRoamingType, request);
        if (response.ErrorCode != 0 || response.GroupId == 0)
        {
            return response.ErrorCode != 0 ? response.ErrorCode : 5004;
        }

        gateSession.GroupId = response.GroupId;
        if (gate.OnlinePlayers.TryGetValue(targetCharacterId, out var targetOnline))
        {
            targetOnline.GroupId = response.GroupId;
        }
        if (gate.OnlinePlayers.TryGetValue(gateSession.CharacterId, out var leaderOnline))
        {
            leaderOnline.GroupId = response.GroupId;
        }

        return 0;
    }

    internal static void LeaveGroup(Scene scene, GateSessionComponent gateSession)
    {
        if (gateSession.GroupId == 0)
        {
            return;
        }

        var gate = scene.GetComponent<GateComponent>();
        if (!gate.Groups.TryGetValue(gateSession.GroupId, out var group))
        {
            gateSession.GroupId = 0;
            return;
        }

        group.MemberCharacterIds.Remove(gateSession.CharacterId);
        gateSession.GroupId = 0;
        if (gate.OnlinePlayers.TryGetValue(gateSession.CharacterId, out var online))
        {
            online.GroupId = 0;
        }

        if (group.MemberCharacterIds.Count == 0)
        {
            gate.Groups.Remove(group.GroupId);
            return;
        }

        if (group.LeaderCharacterId == gateSession.CharacterId)
        {
            group.LeaderCharacterId = group.MemberCharacterIds[0];
        }

        foreach (var memberId in group.MemberCharacterIds)
        {
            if (gate.OnlinePlayers.TryGetValue(memberId, out var memberOnline))
            {
                memberOnline.GroupId = group.GroupId;
            }
        }
    }

    internal static async FTask<(uint errorCode, long guildId, string guildName)> CreateGuild(
        Session session, GateSessionComponent gateSession, string guildName)
    {
        if (string.IsNullOrWhiteSpace(guildName) || guildName.Length < 2 || guildName.Length > 12)
        {
            return (5101, 0, string.Empty);
        }

        if (gateSession.GuildId != 0)
        {
            return (5102, 0, string.Empty);
        }

        var scene = session.Scene;
        using (await scene.CoroutineLockComponent.Wait((int)LockType.Gate_SocialLock, guildName.GetHashCode()))
        {
            if (await scene.World.Database.Exist<GuildRecord>(g => g.GuildName == guildName))
            {
                return (5103, 0, string.Empty);
            }

            var guildRecord = Entity.Create<GuildRecord>(scene, true, true);
            guildRecord.GuildName = guildName;
            guildRecord.LeaderCharacterId = gateSession.CharacterId;
            guildRecord.MembersData = SerializeMembers([gateSession.CharacterId]);
            await scene.World.Database.Save(guildRecord);

            var character = await scene.World.Database.First<Character>(d => d.Id == gateSession.CharacterId);
            if (character != null)
            {
                character.GuildId = guildRecord.Id;
                await scene.World.Database.Save(character);
            }

            gateSession.GuildId = guildRecord.Id;
            var gate = scene.GetComponent<GateComponent>();
            if (gate.OnlinePlayers.TryGetValue(gateSession.CharacterId, out var online))
            {
                online.GuildId = guildRecord.Id;
            }
            var guild = new GuildData
            {
                GuildId = guildRecord.Id,
                GuildName = guildName,
                LeaderCharacterId = gateSession.CharacterId,
            };
            guild.MemberCharacterIds.Add(gateSession.CharacterId);
            gate.Guilds[guildRecord.Id] = guild;

            MapGateSyncHelper.AssignGuild(scene, gateSession.CharacterId, guildRecord.Id, guildName);
            MapGateSyncHelper.NotifyGuildState(scene, guild);
            MapGateSyncHelper.NotifyPlayerStateFromGate(scene, gateSession);

            return (0, guildRecord.Id, guildName);
        }
    }

    internal static async FTask<uint> JoinGuild(Session session, GateSessionComponent gateSession, long guildId)
    {
        if (guildId == 0 || gateSession.GuildId != 0)
        {
            return 5201;
        }

        var scene = session.Scene;
        var guildRecord = await scene.World.Database.First<GuildRecord>(g => g.Id == guildId);
        if (guildRecord == null)
        {
            return 5202;
        }

        var members = DeserializeMembers(guildRecord.MembersData);
        if (members.Contains(gateSession.CharacterId))
        {
            gateSession.GuildId = guildId;
            return 0;
        }

        if (members.Count >= 50)
        {
            return 5203;
        }

        members.Add(gateSession.CharacterId);
        guildRecord.MembersData = SerializeMembers(members);
        await scene.World.Database.Save(guildRecord);

        var character = await scene.World.Database.First<Character>(d => d.Id == gateSession.CharacterId);
        if (character != null)
        {
            character.GuildId = guildId;
            await scene.World.Database.Save(character);
        }

        gateSession.GuildId = guildId;
        var gate = scene.GetComponent<GateComponent>();
        if (gate.OnlinePlayers.TryGetValue(gateSession.CharacterId, out var online))
        {
            online.GuildId = guildId;
        }

        if (!gate.Guilds.TryGetValue(guildId, out var guild))
        {
            guild = new GuildData
            {
                GuildId = guildId,
                GuildName = guildRecord.GuildName,
                Notice = guildRecord.Notice,
                LeaderCharacterId = guildRecord.LeaderCharacterId,
            };
            gate.Guilds[guildId] = guild;
        }

        if (!guild.MemberCharacterIds.Contains(gateSession.CharacterId))
        {
            guild.MemberCharacterIds.Add(gateSession.CharacterId);
        }

        MapGateSyncHelper.NotifyGuildState(scene, guild);
        MapGateSyncHelper.AssignGuild(scene, gateSession.CharacterId, guildId, guildRecord.GuildName);
        MapGateSyncHelper.NotifyPlayerStateFromGate(scene, gateSession);
        return 0;
    }

    internal static void RemoveOnlineSession(Scene scene, GateSessionComponent gateSession)
    {
        LeaveGroup(scene, gateSession);
        RemoveOnlineByCharacterId(scene, gateSession.CharacterId);
    }

    internal static void RemoveOnlineByCharacterId(Scene scene, long characterId)
    {
        var gate = scene.GetComponent<GateComponent>();
        if (!gate.OnlinePlayers.TryGetValue(characterId, out var online))
        {
            return;
        }

        gate.OnlineAccountSessions.Remove(online.AccountId);
        gate.OnlineCharacterSessions.Remove(characterId);
        gate.OnlinePlayers.Remove(characterId);
    }

    private static GateOnlineData ToOnlineData(long sessionRuntimeId, GateSessionComponent gateSession)
        => new()
        {
            SessionRuntimeId = sessionRuntimeId,
            AccountId = gateSession.AccountId,
            CharacterId = gateSession.CharacterId,
            CharacterName = gateSession.CharacterName,
            GroupId = gateSession.GroupId,
            GuildId = gateSession.GuildId,
            MapId = gateSession.MapId,
            PosX = gateSession.PosX,
            PosY = gateSession.PosY,
            Level = gateSession.Level,
        };

    private static bool ShouldReceiveChat(GateSessionComponent sender, GateOnlineData target, uint chatType)
        => chatType switch
        {
            0 => target.MapId == sender.MapId &&
                 Math.Abs(target.PosX - sender.PosX) + Math.Abs(target.PosY - sender.PosY) <= NearbyChatRange,
            1 => true,
            2 => sender.GroupId > 0 && target.GroupId == sender.GroupId,
            3 => sender.GuildId > 0 && target.GuildId == sender.GuildId,
            _ => false,
        };

    private static string SerializeMembers(IEnumerable<long> members)
        => JsonSerializer.Serialize(members, JsonOptions);

    private static List<long> DeserializeMembers(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<long>>(json, JsonOptions) ?? [];
        }
        catch
        {
            return [];
        }
    }
}
