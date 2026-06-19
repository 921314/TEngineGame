namespace Fantasy;

/// <summary>
/// 游戏静态配置（Luban 导表完成前使用手写数据）。
/// </summary>
public static class GameConfigData
{
    public static readonly Dictionary<int, MapConfig> Maps = new()
    {
        [1] = new MapConfig(1, "比奇城", "0", 50, 50, 25, 25),
        [2] = new MapConfig(2, "沃玛森林", "1", 50, 50, 10, 10),
        [3] = new MapConfig(3, "毒蛇山谷", "2", 50, 50, 15, 15),
        [4] = new MapConfig(4, "盟重省", "3", 50, 50, 20, 20),
        [5] = new MapConfig(5, "祖玛寺庙一层", "4", 50, 50, 5, 5),
        [6] = new MapConfig(6, "祖玛寺庙二层", "5", 50, 50, 8, 8),
        [7] = new MapConfig(7, "石墓一层", "6", 50, 50, 10, 10),
        [8] = new MapConfig(8, "石墓二层", "7", 50, 50, 12, 12),
        [9] = new MapConfig(9, "骨魔洞一层", "8", 50, 50, 14, 14),
        [10] = new MapConfig(10, "骨魔洞二层", "9", 50, 50, 16, 16),
        [11] = new MapConfig(11, "牛魔寺庙一层", "10", 50, 50, 18, 18),
        [12] = new MapConfig(12, "牛魔寺庙二层", "11", 50, 50, 20, 20),
        [13] = new MapConfig(13, "赤月峡谷", "12", 50, 50, 22, 22),
        [14] = new MapConfig(14, "封魔谷", "13", 50, 50, 24, 24),
        [15] = new MapConfig(15, "白日门", "14", 50, 50, 26, 26),
        [16] = new MapConfig(16, "魔龙城", "15", 50, 50, 28, 28),
        [17] = new MapConfig(17, "苍月岛", "16", 50, 50, 30, 30),
        [18] = new MapConfig(18, "桃源之门", "17", 50, 50, 32, 32),
    };

    public static readonly Dictionary<int, MonsterConfig> Monsters = new()
    {
        [1] = new MonsterConfig(1, "鸡", 1, 20, 0, 0, 1, 3, 10, 5, 2000, 2500),
        [2] = new MonsterConfig(2, "鹿", 3, 30, 0, 0, 2, 4, 15, 5, 2000, 2500),
        [3] = new MonsterConfig(3, "稻草人", 5, 50, 1, 3, 3, 6, 25, 6, 1800, 2200),
        [4] = new MonsterConfig(4, "钉耙猫", 7, 80, 2, 4, 4, 8, 40, 6, 1800, 2200),
        [5] = new MonsterConfig(5, "多钩猫", 9, 100, 3, 5, 5, 10, 55, 6, 1800, 2000),
        [6] = new MonsterConfig(6, "半兽人", 12, 150, 4, 8, 8, 15, 80, 7, 1600, 2000),
        [7] = new MonsterConfig(7, "沃玛战士", 20, 300, 8, 12, 15, 25, 200, 7, 1500, 1800),
        [8] = new MonsterConfig(8, "沃玛勇士", 22, 400, 10, 15, 18, 30, 280, 7, 1500, 1800),
        [9] = new MonsterConfig(9, "沃玛战将", 25, 500, 12, 18, 22, 35, 350, 8, 1400, 1700),
        [10] = new MonsterConfig(10, "白野猪", 28, 800, 15, 22, 25, 40, 500, 8, 1400, 1600),
    };

    public static readonly Dictionary<int, ItemConfig> Items = new()
    {
        [1] = new ItemConfig(1, "金创药(小)", 0, 1, 50, 100),
        [2] = new ItemConfig(2, "魔法药(小)", 0, 1, 50, 100),
        [3] = new ItemConfig(3, "木剑", 1, 5, 100, 1, 0, 0, 2, 5, 0, 0, 0, 0),
        [4] = new ItemConfig(4, "布衣(男)", 2, 3, 80, 1, 0, 2, 0, 0, 0, 0, 0, 0),
        [5] = new ItemConfig(5, "布衣(女)", 2, 3, 80, 1, 0, 2, 0, 0, 0, 0, 0, 0),
        [6] = new ItemConfig(6, "乌木剑", 1, 6, 200, 1, 0, 0, 4, 8, 0, 0, 0, 0),
        [7] = new ItemConfig(7, "青铜剑", 1, 8, 500, 1, 0, 0, 5, 10, 0, 0, 0, 0),
        [8] = new ItemConfig(8, "铁剑", 1, 10, 800, 1, 0, 0, 6, 12, 0, 0, 0, 0),
        [9] = new ItemConfig(9, "八荒", 1, 12, 1200, 1, 0, 0, 8, 15, 0, 0, 0, 0),
        [10] = new ItemConfig(10, "半月", 1, 15, 2000, 1, 0, 0, 10, 18, 0, 0, 0, 0),
        [11] = new ItemConfig(11, "海魂", 1, 8, 600, 1, 0, 0, 0, 0, 2, 6, 0, 0),
        [12] = new ItemConfig(12, "偃月", 1, 10, 1000, 1, 0, 0, 0, 0, 3, 8, 0, 0),
        [13] = new ItemConfig(13, "降魔", 1, 12, 1500, 1, 0, 0, 0, 0, 4, 10, 0, 0),
        [14] = new ItemConfig(14, "半月道袍", 2, 5, 300, 1, 0, 3, 0, 0, 0, 0, 1, 3),
        [15] = new ItemConfig(15, "金创药(中)", 0, 1, 100, 100),
        [16] = new ItemConfig(16, "魔法药(中)", 0, 1, 100, 100),
        [17] = new ItemConfig(17, "金币", 0, 0, 1, 50000),
        [18] = new ItemConfig(18, "强效金创药", 0, 1, 200, 100),
        [19] = new ItemConfig(19, "强效魔法药", 0, 1, 200, 100),
        [20] = new ItemConfig(20, "随机传送卷", 0, 1, 500, 10),
    };

    public static readonly Dictionary<int, SkillConfig> Skills = new()
    {
        [1] = new SkillConfig(1, "基本剑术", 0, 1, 0, 0, 0, 0),
        [2] = new SkillConfig(2, "攻杀剑术", 0, 7, 0, 0, 5, 1),
        [3] = new SkillConfig(3, "刺杀剑术", 0, 25, 0, 0, 10, 2),
        [4] = new SkillConfig(4, "火球术", 1, 7, 5, 1000, 8, 6),
        [5] = new SkillConfig(5, "雷电术", 1, 17, 12, 1200, 15, 6),
        [6] = new SkillConfig(6, "冰咆哮", 1, 35, 25, 1500, 25, 6),
        [7] = new SkillConfig(7, "治愈术", 2, 7, 5, 1000, 10, 0),
        [8] = new SkillConfig(8, "精神力战法", 2, 9, 0, 0, 3, 0),
        [9] = new SkillConfig(9, "施毒术", 2, 14, 8, 1200, 12, 6),
        [10] = new SkillConfig(10, "召唤骷髅", 2, 19, 15, 2000, 0, 0),
    };

    public static readonly List<DropConfig> Drops =
    [
        new DropConfig(1, 1, 1, 50, 1, 2),
        new DropConfig(2, 1, 17, 80, 1, 5),
        new DropConfig(3, 2, 1, 40, 1, 1),
        new DropConfig(4, 2, 17, 70, 1, 3),
        new DropConfig(5, 3, 1, 60, 1, 2),
        new DropConfig(6, 3, 3, 10, 1, 1),
        new DropConfig(7, 4, 1, 50, 1, 2),
        new DropConfig(8, 4, 17, 60, 1, 5),
        new DropConfig(9, 5, 2, 40, 1, 1),
        new DropConfig(10, 6, 15, 30, 1, 1),
        new DropConfig(11, 6, 17, 90, 5, 20),
        new DropConfig(12, 7, 15, 50, 1, 2),
        new DropConfig(13, 7, 18, 20, 1, 1),
        new DropConfig(14, 8, 16, 40, 1, 2),
        new DropConfig(15, 9, 7, 15, 1, 1),
        new DropConfig(16, 10, 9, 10, 1, 1),
    ];

    public static List<DropConfig> GetDropsByMonster(int monsterId)
        => Drops.Where(d => d.MonsterId == monsterId).ToList();
}

public readonly record struct MapConfig(
    int Id, string Name, string FileName, int Width, int Height, int SafeZoneX, int SafeZoneY);

public readonly record struct MonsterConfig(
    int Id, string Name, int Level, int Hp, int MinAc, int MaxAc, int MinDc, int MaxDc,
    int Exp, int ViewRange, int MoveSpeed, int AttackSpeed);

public readonly record struct ItemConfig(
    int Id, string Name, int Type, int Weight, int Price, int StackSize,
    int MinAc = 0, int MaxAc = 0, int MinDc = 0, int MaxDc = 0,
    int MinMc = 0, int MaxMc = 0, int MinSc = 0, int MaxSc = 0);

public readonly record struct SkillConfig(
    int Id, string Name, int Class, int Level, int MpCost, int Delay, int Power, int Range);

public readonly record struct DropConfig(
    int Id, int MonsterId, int ItemId, int Rate, int MinCount, int MaxCount);

public enum MirClassType : byte
{
    Warrior = 0,
    Wizard = 1,
    Taoist = 2,
}

public enum MirGenderType : byte
{
    Male = 0,
    Female = 1,
}

public enum MapObjectType : byte
{
    Player = 1,
    Monster = 2,
    Item = 3,
    Npc = 4,
}

public enum ChatChannelType : byte
{
    Normal = 0,
    Group = 1,
    Guild = 2,
    System = 3,
}
