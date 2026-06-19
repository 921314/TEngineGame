using Fantasy;
using Fantasy.Platform.Net;

namespace System;

internal static class GateGmHelper
{
    internal static bool TryForwardToMap(Scene scene, GateSessionComponent gateSession, string message)
    {
        if (ProgramDefine.RuntimeMode != ProcessMode.Develop)
        {
            return false;
        }

        if (!message.StartsWith("@gm", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var mapScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Map);
        if (mapScenes.Count == 0)
        {
            return true;
        }

        var cmd = G2M_GmCommand.Create();
        cmd.CharacterId = gateSession.CharacterId;
        cmd.CommandLine = message;
        scene.Send(mapScenes[0].Address, cmd);
        return true;
    }
}
