using Fantasy;
using Fantasy.Async;
using Fantasy.Network.Interface;

namespace System;

public sealed class G2M_AssignGuildHandler : Address<Scene, G2M_AssignGuild>
{
    protected override async FTask Run(Scene scene, G2M_AssignGuild message)
    {
        var world = scene.GetComponent<MapWorldComponent>();
        var player = world.Objects.Values.FirstOrDefault(o =>
            o.ObjectType == MapObjectType.Player && o.CharacterId == message.CharacterId);
        if (player == null)
        {
            return;
        }

        player.GuildId = message.GuildId;
        if (!world.Guilds.TryGetValue(message.GuildId, out var guild))
        {
            guild = new GuildData
            {
                GuildId = message.GuildId,
                GuildName = message.GuildName,
                LeaderCharacterId = message.CharacterId,
            };
            guild.MemberCharacterIds.Add(message.CharacterId);
            world.Guilds[message.GuildId] = guild;
        }

        MapWorldHelper.PushGuildInfo(world, guild);
        MapGateSyncHelper.NotifyPlayerState(player);
        await FTask.CompletedTask;
    }
}

public sealed class G2M_GmCommandHandler : Address<Scene, G2M_GmCommand>
{
    protected override async FTask Run(Scene scene, G2M_GmCommand message)
    {
        var world = scene.GetComponent<MapWorldComponent>();
        var player = world.Objects.Values.FirstOrDefault(o =>
            o.ObjectType == MapObjectType.Player && o.CharacterId == message.CharacterId);
        if (player != null)
        {
            GmCommandHelper.TryHandle(scene, player, message.CommandLine);
        }

        await FTask.CompletedTask;
    }
}
