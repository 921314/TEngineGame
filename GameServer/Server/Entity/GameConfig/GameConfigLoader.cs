using Fantasy;

namespace System;

/// <summary>
/// 游戏配置加载入口。Luban 导表完成后在此切换为 Binary 加载。
/// </summary>
public static class GameConfigLoader
{
    private static bool _initialized;

    public static void Initialize()
    {
        if (_initialized)
        {
            return;
        }

        _initialized = true;
        Log.Info($"[GameConfig] 已加载手写配置: 地图={GameConfigData.Maps.Count} 怪物={GameConfigData.Monsters.Count} 物品={GameConfigData.Items.Count} 技能={GameConfigData.Skills.Count}");
    }
}
