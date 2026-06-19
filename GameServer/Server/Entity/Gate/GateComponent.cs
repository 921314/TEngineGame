using Fantasy.Entitas;

namespace Fantasy;

public sealed class GateComponent : Entity
{
    public readonly Dictionary<long, long> OnlineAccountSessions = new();
    public readonly Dictionary<long, long> OnlineCharacterSessions = new();
    public readonly Dictionary<long, GateOnlineData> OnlinePlayers = new();
    public readonly Dictionary<uint, GroupData> Groups = new();
    public uint NextGroupId = 1;
    public readonly Dictionary<long, GuildData> Guilds = new();
    public long NextGuildId = 1;
}

public sealed class GateOnlineData
{
    public long SessionRuntimeId { get; set; }
    public long AccountId { get; set; }
    public long CharacterId { get; set; }
    public string CharacterName { get; set; } = string.Empty;
    public uint GroupId { get; set; }
    public long GuildId { get; set; }
    public int MapId { get; set; } = 1;
    public int PosX { get; set; }
    public int PosY { get; set; }
    public ushort Level { get; set; } = 1;
}
