using Fantasy;
using Fantasy.Async;
using Fantasy.Network.Interface;

namespace System;

public sealed class M2G_UpdatePlayerStateHandler : Address<Scene, M2G_UpdatePlayerState>
{
    protected override async FTask Run(Scene scene, M2G_UpdatePlayerState message)
    {
        GateSocialHelper.UpdatePlayerState(scene, message);
        await FTask.CompletedTask;
    }
}

public sealed class M2G_SyncGroupStateHandler : Address<Scene, M2G_SyncGroupState>
{
    protected override async FTask Run(Scene scene, M2G_SyncGroupState message)
    {
        GateSocialHelper.SyncGroupState(scene, message);
        await FTask.CompletedTask;
    }
}

public sealed class M2G_SyncGuildStateHandler : Address<Scene, M2G_SyncGuildState>
{
    protected override async FTask Run(Scene scene, M2G_SyncGuildState message)
    {
        GateSocialHelper.SyncGuildState(scene, message);
        await FTask.CompletedTask;
    }
}

public sealed class M2G_PlayerOfflineHandler : Address<Scene, M2G_PlayerOffline>
{
    protected override async FTask Run(Scene scene, M2G_PlayerOffline message)
    {
        GateSocialHelper.RemoveOnlineByCharacterId(scene, message.CharacterId);
        await FTask.CompletedTask;
    }
}
