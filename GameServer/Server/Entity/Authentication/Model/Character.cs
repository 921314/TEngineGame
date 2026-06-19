using Fantasy.Entitas;

namespace Fantasy;

public class Character : Entity
{
    public long AccountId { get; set; }
    public string Name { get; set; } = string.Empty;
    public byte Class { get; set; }
    public byte Gender { get; set; }
    public ushort Level { get; set; } = 1;
    public int MapId { get; set; } = 1;
    public int PosX { get; set; }
    public int PosY { get; set; }
    public byte Direction { get; set; }
    public int Hp { get; set; } = 100;
    public int MaxHp { get; set; } = 100;
    public int Mp { get; set; } = 50;
    public int MaxMp { get; set; } = 50;
    public long Exp { get; set; }
    public long Gold { get; set; }
    public long GuildId { get; set; }
    public string InventoryData { get; set; } = string.Empty;
    public string EquipmentData { get; set; } = string.Empty;
    public string SkillsData { get; set; } = string.Empty;
    public bool Deleted { get; set; }
    public long CreateTime { get; set; }
    public long LastLoginTime { get; set; }
}
