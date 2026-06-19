# 地图碰撞数据

将传奇 `.map` 文件按 `GameConfigData.Maps` 中的 `FileName` 命名后放入此目录。

示例：
- `0.map` → 比奇城（MapId=1, FileName="0"）
- `1.map` → 沃玛森林（MapId=2, FileName="1"）

支持格式：Type0 / Type1 / Type2 / Type3 / Type100（#C#）

来源：可从 Crystal-master 或水晶三端客户端资源目录复制 `.map` 文件。

未放置文件时，服务端自动使用配置尺寸的矩形边界占位碰撞。

可通过环境变量 `MAP_DATA_DIR` 指定其他目录。
