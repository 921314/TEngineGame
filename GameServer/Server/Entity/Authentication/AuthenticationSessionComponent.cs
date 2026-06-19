using Fantasy.Entitas;

namespace Fantasy;

public sealed class AuthenticationSessionComponent : Entity
{
    public long AccountId { get; set; }
    public string UserName { get; set; } = string.Empty;
}

public sealed class GateSessionComponent : Entity
{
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
