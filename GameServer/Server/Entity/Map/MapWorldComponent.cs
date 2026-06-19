using Fantasy.Entitas;

namespace Fantasy;

public sealed class MapWorldComponent : Entity
{
    public readonly Dictionary<int, MapInstanceComponent> Maps = new();
    public readonly Dictionary<uint, MapObjectComponent> Objects = new();
    public readonly Dictionary<long, uint> CharacterObjectIds = new();
    public uint NextObjectId = 1000;
    public readonly Dictionary<uint, GroupData> Groups = new();
    public uint NextGroupId = 1;
    public readonly Dictionary<long, GuildData> Guilds = new();
    public long NextGuildId = 1;
    public readonly Random Random = new();
}

public sealed class MapInstanceComponent : Entity
{
    public int MapId { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }
    public bool[,] Walkable = null!;
    public bool CollisionLoadedFromFile { get; set; }
    public readonly HashSet<uint> PlayerObjectIds = new();
    public readonly HashSet<uint> MonsterObjectIds = new();
    public readonly List<MonsterSpawnPoint> SpawnPoints = new();
}

public sealed class MapObjectComponent : Entity
{
    public uint ObjectId { get; set; }
    public MapObjectType ObjectType { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MapId { get; set; }
    public int PosX { get; set; }
    public int PosY { get; set; }
    public byte Direction { get; set; }
    public ushort Level { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Mp { get; set; }
    public int MaxMp { get; set; }
    public long CharacterId { get; set; }
    public long AccountId { get; set; }
    public int MonsterInfoId { get; set; }
    public byte Class { get; set; }
    public long LastMoveTime { get; set; }
    public long LastAttackTime { get; set; }
    public long TargetObjectId { get; set; }
    public bool Dead { get; set; }
    public long RespawnTime { get; set; }
    public readonly List<ItemStackData> Inventory = new();
    public readonly Dictionary<int, ItemStackData> Equipment = new();
    public readonly Dictionary<int, byte> LearnedSkills = new();
    public readonly Dictionary<int, long> SkillCooldowns = new();
    public int MinDc { get; set; }
    public int MaxDc { get; set; }
    public int MinAc { get; set; }
    public int MaxAc { get; set; }
    public int MinMc { get; set; }
    public int MaxMc { get; set; }
    public int MinSc { get; set; }
    public int MaxSc { get; set; }
    public uint GroupId { get; set; }
    public long GuildId { get; set; }
    public int Exp { get; set; }
    public long Gold { get; set; }
    public int DropItemInfoId { get; set; }
    public int DropCount { get; set; }
}

public sealed class MonsterSpawnPoint
{
    public int MonsterInfoId { get; set; }
    public int PosX { get; set; }
    public int PosY { get; set; }
    public int Count { get; set; }
    public int Spawned { get; set; }
}

public sealed class ItemStackData
{
    public long UniqueId { get; set; }
    public int ItemInfoId { get; set; }
    public int Count { get; set; }
    public int Slot { get; set; }
    public int Durability { get; set; } = 100;
}

public sealed class GroupData
{
    public uint GroupId { get; set; }
    public long LeaderCharacterId { get; set; }
    public readonly List<long> MemberCharacterIds = new();
}

public sealed class GuildData
{
    public long GuildId { get; set; }
    public string GuildName { get; set; } = string.Empty;
    public string Notice { get; set; } = string.Empty;
    public long LeaderCharacterId { get; set; }
    public readonly List<long> MemberCharacterIds = new();
}

[MemoryPack.MemoryPackable]
public sealed partial class PlayerEnterMapArgs : Entity
{
    public long AccountId { get; set; }
    public long CharacterId { get; set; }
    public string CharacterName { get; set; } = string.Empty;
    public byte Class { get; set; }
    public byte Gender { get; set; }
    public ushort Level { get; set; }
    public int MapId { get; set; }
    public int PosX { get; set; }
    public int PosY { get; set; }
    public byte Direction { get; set; }
    public int Hp { get; set; }
    public int MaxHp { get; set; }
    public int Mp { get; set; }
    public int MaxMp { get; set; }
}
