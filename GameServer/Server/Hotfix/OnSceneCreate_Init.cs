using Fantasy;
using Fantasy.Async;
using Fantasy.Event;

namespace System;

public sealed class OnSceneCreate_Init : AsyncEventSystem<OnCreateScene>
{
    protected override async FTask Handler(OnCreateScene self)
    {
        var scene = self.Scene;
        switch (scene.SceneType)
        {
            case SceneType.Authentication:
                scene.AddComponent<AuthenticationComponent>();
                break;
            case SceneType.Gate:
                scene.AddComponent<GateComponent>();
                Log.Debug("Gate服务器启动成功");
                break;
            case SceneType.Map:
                scene.AddComponent<MapWorldComponent>();
                Log.Debug("Map服务器启动成功");
                break;
        }

        await FTask.CompletedTask;
    }
}
