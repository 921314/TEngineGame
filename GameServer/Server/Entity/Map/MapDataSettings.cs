namespace Fantasy;

/// <summary>
/// 地图数据目录配置。将水晶/Crystal 的 .map 文件放入 Data/Maps/{FileName}.map。
/// 可通过环境变量 MAP_DATA_DIR 覆盖目录路径。
/// </summary>
public static class MapDataSettings
{
    private static string? _resolvedDirectory;

    public static string MapDirectory => _resolvedDirectory ??= ResolveMapDirectory();

    public static string GetMapFilePath(string fileName) => Path.Combine(MapDirectory, $"{fileName}.map");

    private static string ResolveMapDirectory()
    {
        var env = Environment.GetEnvironmentVariable("MAP_DATA_DIR");
        if (!string.IsNullOrWhiteSpace(env))
        {
            Directory.CreateDirectory(env);
            return env;
        }

        var candidates = new[]
        {
            Path.Combine(AppContext.BaseDirectory, "Data", "Maps"),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "Data", "Maps")),
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "Maps")),
        };

        foreach (var dir in candidates)
        {
            if (Directory.Exists(dir))
            {
                return dir;
            }
        }

        var defaultDir = Path.Combine(AppContext.BaseDirectory, "Data", "Maps");
        Directory.CreateDirectory(defaultDir);
        return defaultDir;
    }
}
