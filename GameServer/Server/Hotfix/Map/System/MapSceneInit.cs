using Fantasy;
using Fantasy.Async;
using Fantasy.Entitas.Interface;
using Fantasy.Event;
using Fantasy.Network.Roaming;
using Fantasy.Platform.Net;

namespace System;

public sealed class MapOnCreateTerminusHandler : AsyncEventSystem<OnCreateTerminus>
{
    protected override async FTask Handler(OnCreateTerminus self)
    {
        if (self.Terminus.RoamingType != RoamingType.MapRoamingType)
        {
            return;
        }

        var scene = self.Scene;
        var world = scene.GetComponent<MapWorldComponent>();

        if (self.Type == CreateTerminusType.Link)
        {
            var player = await self.Terminus.LinkTerminusEntity<MapObjectComponent>(autoDispose: true);
            if (player == null)
            {
                self.Args?.Dispose();
                return;
            }

            if (self.Args is PlayerEnterMapArgs enterArgs)
            {
                MapWorldHelper.RegisterPlayer(world, player, enterArgs);
                await CharacterBagHelper.LoadFromCharacter(scene, player);
                if (player.Inventory.Count == 0)
                {
                    MapWorldHelper.GiveStarterItems(player);
                }
                else
                {
                    MapWorldHelper.RecalculateCombatStats(player);
                }

                MapSkillHelper.AutoLearnSkills(player);
                MapSkillHelper.PushSkillList(player);
                MapGateSyncHelper.NotifyPlayerState(player);

                enterArgs.Dispose();
            }

            MapPushHelper.SendInitialView(world, player);
        }

        await FTask.CompletedTask;
    }
}

public sealed class MapOnDisposeTerminusHandler : AsyncEventSystem<OnDisposeTerminus>
{
    protected override async FTask Handler(OnDisposeTerminus self)
    {
        if (self.Scene.SceneType != SceneType.Map)
        {
            return;
        }

        if (self.Terminus.RoamingType != RoamingType.MapRoamingType)
        {
            return;
        }

        if (self.Terminus.TerminusEntity is not MapObjectComponent player || player.IsDisposed)
        {
            return;
        }

        var world = self.Scene.GetComponent<MapWorldComponent>();
        await CharacterSaveHelper.SaveCharacterFromPlayer(self.Scene, player);
        MapWorldHelper.RemovePlayerFromWorld(world, player);
        NotifyGatePlayerOffline(self.Scene, player.CharacterId);
        await FTask.CompletedTask;
    }

    private static void NotifyGatePlayerOffline(Scene scene, long characterId)
    {
        if (characterId == 0)
        {
            return;
        }

        var gateScenes = SceneConfigData.Instance.GetSceneBySceneType(SceneType.Gate);
        if (gateScenes.Count == 0)
        {
            return;
        }

        var message = M2G_PlayerOffline.Create();
        message.CharacterId = characterId;
        scene.Send(gateScenes[0].Address, message);
    }
}

public sealed class MapWorldUpdateSystem : UpdateSystem<MapWorldComponent>
{
    protected override void Update(MapWorldComponent self)
    {
        self.Update().Coroutine();
    }
}

public sealed class MapWorldAwakeSystem : AwakeSystem<MapWorldComponent>
{
    protected override void Awake(MapWorldComponent self)
    {
        self.Initialize();
        CharacterSaveHelper.StartAutoSave(self.Scene);
        GameConfigLoader.Initialize();
    }
}
