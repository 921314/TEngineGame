using Fantasy;
using Fantasy.Async;
using Fantasy.Platform.Net;

namespace System;

internal static class CharacterSaveHelper
{
    private const int AutoSaveIntervalMs = 300_000;

    internal static void StartAutoSave(Scene scene)
    {
        FTask.RepeatedTimer(scene, AutoSaveIntervalMs, () =>
        {
            SaveAllOnlinePlayers(scene).Coroutine();
        });
        Log.Info("[Save] 自动存档已启动，间隔 300 秒");
    }

    internal static async FTask SaveAllOnlinePlayers(Scene scene)
    {
        var world = scene.GetComponent<MapWorldComponent>();
        foreach (var player in world.Objects.Values
                     .Where(o => o.ObjectType == MapObjectType.Player && !o.Dead && o.CharacterId > 0)
                     .ToList())
        {
            await SaveCharacterFromPlayer(scene, player);
        }
    }

    internal static async FTask SaveCharacterFromPlayer(Scene scene, MapObjectComponent player)
    {
        if (player.CharacterId == 0)
        {
            return;
        }

        var character = await scene.World.Database.First<Character>(d =>
            d.Id == player.CharacterId && d.AccountId == player.AccountId && !d.Deleted);
        if (character == null)
        {
            return;
        }

        character.MapId = player.MapId;
        character.PosX = player.PosX;
        character.PosY = player.PosY;
        character.Direction = player.Direction;
        character.Level = player.Level;
        character.Hp = player.Hp;
        character.MaxHp = player.MaxHp;
        character.Mp = player.Mp;
        character.MaxMp = player.MaxMp;
        character.Exp = player.Exp;
        character.GuildId = player.GuildId;
        CharacterBagHelper.SaveToCharacter(character, player);
        await scene.World.Database.Save(character);
        Log.Debug($"[Save] 角色 {character.Name}({character.Id}) Lv={character.Level} Map={character.MapId}");
    }
}
