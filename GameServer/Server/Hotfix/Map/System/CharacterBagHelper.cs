using System.Text.Json;
using Fantasy;
using Fantasy.Async;

namespace System;

internal static class CharacterBagHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    internal static async FTask LoadFromCharacter(Scene scene, MapObjectComponent player)
    {
        var character = await scene.World.Database.First<Character>(d =>
            d.Id == player.CharacterId && d.AccountId == player.AccountId && !d.Deleted);
        if (character == null)
        {
            return;
        }

        player.Exp = (int)Math.Min(int.MaxValue, character.Exp);
        player.Gold = character.Gold;
        player.GuildId = character.GuildId;
        player.Inventory.Clear();
        player.Equipment.Clear();

        foreach (var item in DeserializeItems(character.InventoryData))
        {
            player.Inventory.Add(item);
        }

        foreach (var pair in DeserializeEquipment(character.EquipmentData))
        {
            player.Equipment[pair.Key] = pair.Value;
        }

        player.LearnedSkills.Clear();
        foreach (var pair in DeserializeSkills(character.SkillsData))
        {
            player.LearnedSkills[pair.Key] = pair.Value;
        }
    }

    internal static void SaveToCharacter(Character character, MapObjectComponent player)
    {
        character.Exp = player.Exp;
        character.Gold = player.Gold;
        character.GuildId = player.GuildId;
        character.InventoryData = SerializeItems(player.Inventory);
        character.EquipmentData = SerializeEquipment(player.Equipment);
        character.SkillsData = SerializeSkills(player.LearnedSkills);
    }

    private static string SerializeItems(IEnumerable<ItemStackData> items)
        => JsonSerializer.Serialize(items.Select(ToDto), JsonOptions);

    private static string SerializeEquipment(IReadOnlyDictionary<int, ItemStackData> equipment)
        => JsonSerializer.Serialize(equipment.ToDictionary(p => p.Key, p => ToDto(p.Value)), JsonOptions);

    private static string SerializeSkills(IReadOnlyDictionary<int, byte> skills)
        => JsonSerializer.Serialize(skills, JsonOptions);

    private static Dictionary<int, byte> DeserializeSkills(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<int, byte>();
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<int, byte>>(json, JsonOptions)
                   ?? new Dictionary<int, byte>();
        }
        catch
        {
            return new Dictionary<int, byte>();
        }
    }

    private static List<ItemStackData> DeserializeItems(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        try
        {
            var dtos = JsonSerializer.Deserialize<List<ItemStackDto>>(json, JsonOptions);
            return dtos?.Select(FromDto).ToList() ?? [];
        }
        catch
        {
            return [];
        }
    }

    private static Dictionary<int, ItemStackData> DeserializeEquipment(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return new Dictionary<int, ItemStackData>();
        }

        try
        {
            var dtos = JsonSerializer.Deserialize<Dictionary<int, ItemStackDto>>(json, JsonOptions);
            return dtos?.ToDictionary(p => p.Key, p => FromDto(p.Value)) ?? new Dictionary<int, ItemStackData>();
        }
        catch
        {
            return new Dictionary<int, ItemStackData>();
        }
    }

    private static ItemStackDto ToDto(ItemStackData item) => new()
    {
        UniqueId = item.UniqueId,
        ItemInfoId = item.ItemInfoId,
        Count = item.Count,
        Slot = item.Slot,
        Durability = item.Durability,
    };

    private static ItemStackData FromDto(ItemStackDto dto) => new()
    {
        UniqueId = dto.UniqueId,
        ItemInfoId = dto.ItemInfoId,
        Count = dto.Count,
        Slot = dto.Slot,
        Durability = dto.Durability,
    };

    private sealed class ItemStackDto
    {
        public long UniqueId { get; set; }
        public int ItemInfoId { get; set; }
        public int Count { get; set; }
        public int Slot { get; set; }
        public int Durability { get; set; } = 100;
    }
}
