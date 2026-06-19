using Fantasy.Entitas;

namespace Fantasy;

public class GuildRecord : Entity
{
    public string GuildName { get; set; } = string.Empty;
    public string Notice { get; set; } = string.Empty;
    public long LeaderCharacterId { get; set; }
    public string MembersData { get; set; } = "[]";
}
