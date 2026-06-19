using Fantasy;
using Fantasy.Async;
using Fantasy.Entitas;
using Fantasy.Network;
using Fantasy.Network.Interface;
using Fantasy.Network.Roaming;
using Fantasy.Platform.Net;

namespace System;

public sealed class C2G_EnterGameRequestHandler : MessageRPC<C2G_EnterGameRequest, G2C_EnterGameResponse>
{
    protected override async FTask Run(Session session, C2G_EnterGameRequest request, G2C_EnterGameResponse response, Action reply)
    {
        var scene = session.Scene;
        if (!TokenHelper.TryValidateToken(request.Token, out var accountId, out _))
        {
            response.ErrorCode = 3001;
            return;
        }

        using (await scene.CoroutineLockComponent.Wait((int)LockType.Gate_EnterLock, (int)request.CharacterId))
        {
            var authScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Authentication);
            if (authScenes.Count == 0)
            {
                response.ErrorCode = 3002;
                return;
            }

            var character = await scene.World.Database.First<Character>(d =>
                d.Id == request.CharacterId && d.AccountId == accountId && !d.Deleted);
            if (character == null)
            {
                response.ErrorCode = 3003;
                return;
            }

            var gate = scene.GetComponent<GateComponent>();
            var roamingResult = await session.TryCreateRoaming(request.CharacterId, 180000);
            if (roamingResult.Status == CreateRoamingStatus.SessionAlreadyHasRoaming)
            {
                response.ErrorCode = 3004;
                return;
            }

            var mapScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Map);
            if (mapScenes.Count == 0)
            {
                response.ErrorCode = 3005;
                return;
            }

            var enterArgs = Entity.Create<PlayerEnterMapArgs>(scene);
            enterArgs.AccountId = accountId;
            enterArgs.CharacterId = character.Id;
            enterArgs.CharacterName = character.Name;
            enterArgs.Class = character.Class;
            enterArgs.Gender = character.Gender;
            enterArgs.Level = character.Level;
            enterArgs.MapId = character.MapId;
            enterArgs.PosX = character.PosX;
            enterArgs.PosY = character.PosY;
            enterArgs.Direction = character.Direction;
            enterArgs.Hp = character.Hp;
            enterArgs.MaxHp = character.MaxHp;
            enterArgs.Mp = character.Mp;
            enterArgs.MaxMp = character.MaxMp;

            var errorCode = await roamingResult.Roaming.Link(session, mapScenes[0], RoamingType.MapRoamingType, enterArgs);
            enterArgs.Dispose();
            if (errorCode != 0)
            {
                response.ErrorCode = errorCode;
                return;
            }

            var gateSession = session.AddComponent<GateSessionComponent>();
            gateSession.AccountId = accountId;
            gateSession.CharacterId = character.Id;
            gateSession.CharacterName = character.Name;
            GateSocialHelper.InitGateSession(gateSession, character);
            GateSocialHelper.RegisterOnlinePlayer(gate, session, gateSession);

            character.LastLoginTime = Fantasy.Helper.TimeHelper.Now;
            await scene.World.Database.Save(character);

            response.CharacterId = character.Id;
            response.CharacterName = character.Name;
            response.MapId = (uint)character.MapId;
            response.PosX = character.PosX;
            response.PosY = character.PosY;
            response.Direction = character.Direction;
            response.Level = character.Level;
            response.CharClass = character.Class;
            response.Hp = (uint)character.Hp;
            response.MaxHp = (uint)character.MaxHp;
            response.Mp = (uint)character.Mp;
            response.MaxMp = (uint)character.MaxMp;
        }

        await FTask.CompletedTask;
    }
}

public sealed class C2G_HeartbeatHandler : Message<C2G_Heartbeat>
{
    protected override async FTask Run(Session session, C2G_Heartbeat message)
    {
        await FTask.CompletedTask;
    }
}

public sealed class C2G_ChatHandler : Message<C2G_Chat>
{
    protected override async FTask Run(Session session, C2G_Chat message)
    {
        var gateSession = session.GetComponent<GateSessionComponent>();
        if (gateSession == null || string.IsNullOrWhiteSpace(message.Message))
        {
            return;
        }

        if (GateGmHelper.TryForwardToMap(session.Scene, gateSession, message.Message))
        {
            return;
        }

        GateSocialHelper.BroadcastChat(session.Scene, gateSession, message.ChatType, message.Message);
        await FTask.CompletedTask;
    }
}

public sealed class C2G_GroupInviteRequestHandler : MessageRPC<C2G_GroupInviteRequest, G2C_GroupInviteResponse>
{
    protected override async FTask Run(Session session, C2G_GroupInviteRequest request, G2C_GroupInviteResponse response, Action reply)
    {
        var gateSession = session.GetComponent<GateSessionComponent>();
        if (gateSession == null)
        {
            response.ErrorCode = 5000;
            return;
        }

        response.ErrorCode = await GateSocialHelper.InviteGroup(session, gateSession, request.TargetCharacterId);
        response.GroupId = gateSession.GroupId;
        await FTask.CompletedTask;
    }
}

public sealed class C2G_GroupLeaveRequestHandler : MessageRPC<C2G_GroupLeaveRequest, G2C_GroupLeaveResponse>
{
    protected override async FTask Run(Session session, C2G_GroupLeaveRequest request, G2C_GroupLeaveResponse response, Action reply)
    {
        var gateSession = session.GetComponent<GateSessionComponent>();
        if (gateSession == null)
        {
            response.ErrorCode = 5000;
            return;
        }

        GateSocialHelper.LeaveGroup(session.Scene, gateSession);
        response.ErrorCode = 0;
        await FTask.CompletedTask;
    }
}

public sealed class C2G_GuildCreateRequestHandler : MessageRPC<C2G_GuildCreateRequest, G2C_GuildCreateResponse>
{
    protected override async FTask Run(Session session, C2G_GuildCreateRequest request, G2C_GuildCreateResponse response, Action reply)
    {
        var gateSession = session.GetComponent<GateSessionComponent>();
        if (gateSession == null)
        {
            response.ErrorCode = 5100;
            return;
        }

        var result = await GateSocialHelper.CreateGuild(session, gateSession, request.GuildName);
        response.ErrorCode = result.errorCode;
        response.GuildId = result.guildId;
        response.GuildName = result.guildName;
        await FTask.CompletedTask;
    }
}

public sealed class C2G_GuildJoinRequestHandler : MessageRPC<C2G_GuildJoinRequest, G2C_GuildJoinResponse>
{
    protected override async FTask Run(Session session, C2G_GuildJoinRequest request, G2C_GuildJoinResponse response, Action reply)
    {
        var gateSession = session.GetComponent<GateSessionComponent>();
        if (gateSession == null)
        {
            response.ErrorCode = 5200;
            return;
        }

        response.ErrorCode = await GateSocialHelper.JoinGuild(session, gateSession, request.GuildId);
        await FTask.CompletedTask;
    }
}
