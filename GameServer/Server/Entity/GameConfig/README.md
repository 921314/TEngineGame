# GameConfig 导表说明

当前服务端使用 `GameConfigData.cs` 手写静态配置。Luban 导表管线恢复后按以下步骤迁移。

## 目录规划

```
GameConfig/
├── Defines/          # Luban 类型定义
├── Datas/            # Excel/JSON 源表
├── Binary/           # 导出的 .bytes（运行时加载）
└── README.md
```

## 迁移步骤

1. 在 `Datas/` 放置地图、怪物、物品、技能等表
2. 配置 Luban 生成 C# + Binary 到 `Server/Entity/GameConfig/`
3. 在 `GameConfigLoader.Initialize()` 中改为读取 `Binary/` 并填充运行时字典
4. 删除或降级 `GameConfigData.cs` 为 fallback

## 当前状态

- `GameConfigData`：18 张地图、10 种怪物、20 种物品、10 个技能
- `ServerConfigSystem.cs`：因 Luban 未通，仍被 Entity.csproj 排除
- 运行时入口：`GameConfigLoader.Initialize()`（Map 场景 Awake 时调用）
