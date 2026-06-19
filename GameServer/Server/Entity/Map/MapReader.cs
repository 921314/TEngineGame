namespace Fantasy;

public sealed class MapCollisionData
{
    public int Width { get; set; }
    public int Height { get; set; }
    public bool[,] Walkable { get; set; } = null!;
    public bool LoadedFromFile { get; set; }
}

/// <summary>
/// 传奇 .map 碰撞读取器（参考 Crystal Map.cs / 水晶 MapCode.cs）。
/// 服务端仅解析可走/阻挡，不加载贴图资源。
/// </summary>
public static class MapReader
{
    public static MapCollisionData Load(string fileName, int fallbackWidth, int fallbackHeight)
    {
        var path = MapDataSettings.GetMapFilePath(fileName);
        if (!File.Exists(path))
        {
            Log.Warning($"[MapReader] 未找到地图文件 {path}，使用配置尺寸占位碰撞 {fallbackWidth}x{fallbackHeight}");
            return CreateFallback(fileName, fallbackWidth, fallbackHeight);
        }

        try
        {
            var bytes = File.ReadAllBytes(path);
            var mapType = DetectMapType(bytes);
            var result = mapType switch
            {
                100 => LoadType100(bytes),
                1 => LoadType1(bytes),
                2 => LoadType2(bytes),
                3 => LoadType3(bytes),
                _ => LoadType0(bytes),
            };
            result.LoadedFromFile = true;
            Log.Info($"[MapReader] 加载 {path} 格式={mapType} 尺寸={result.Width}x{result.Height}");
            return result;
        }
        catch (Exception ex)
        {
            Log.Error($"[MapReader] 解析 {path} 失败: {ex.Message}，回退占位碰撞");
            return CreateFallback(fileName, fallbackWidth, fallbackHeight);
        }
    }

    public static (int x, int y) ResolveSpawnPosition(MapCollisionData collision, int preferredX, int preferredY, int safeX, int safeY)
    {
        if (IsWalkable(collision, preferredX, preferredY))
        {
            return (preferredX, preferredY);
        }

        if (IsWalkable(collision, safeX, safeY))
        {
            return (safeX, safeY);
        }

        var found = FindNearestWalkable(collision, safeX, safeY, 32);
        return found ?? (Math.Clamp(safeX, 0, collision.Width - 1), Math.Clamp(safeY, 0, collision.Height - 1));
    }

    private static MapCollisionData CreateFallback(string fileName, int width, int height)
    {
        var walkable = new bool[width, height];
        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                walkable[x, y] = x > 0 && y > 0 && x < width - 1 && y < height - 1;
            }
        }

        return new MapCollisionData
        {
            Width = width,
            Height = height,
            Walkable = walkable,
            LoadedFromFile = false,
        };
    }

    private static bool IsWalkable(MapCollisionData collision, int x, int y)
        => x >= 0 && y >= 0 && x < collision.Width && y < collision.Height && collision.Walkable[x, y];

    private static (int x, int y)? FindNearestWalkable(MapCollisionData collision, int centerX, int centerY, int maxRadius)
    {
        for (var radius = 0; radius <= maxRadius; radius++)
        {
            for (var dx = -radius; dx <= radius; dx++)
            {
                for (var dy = -radius; dy <= radius; dy++)
                {
                    if (Math.Abs(dx) != radius && Math.Abs(dy) != radius)
                    {
                        continue;
                    }

                    var x = centerX + dx;
                    var y = centerY + dy;
                    if (IsWalkable(collision, x, y))
                    {
                        return (x, y);
                    }
                }
            }
        }

        return null;
    }

    private static byte DetectMapType(byte[] input)
    {
        if (input.Length < 4)
        {
            return 0;
        }

        if (input[2] == 0x43 && input[3] == 0x23)
        {
            return 100;
        }

        if (input[0] == 0)
        {
            return 5;
        }

        if (input.Length > 14 && input[0] == 0x0F && input[5] == 0x53 && input[14] == 0x33)
        {
            return 6;
        }

        if (input.Length > 19 && input[0] == 0x15 && input[4] == 0x32 && input[6] == 0x41 && input[19] == 0x31)
        {
            return 4;
        }

        if (input.Length > 14 && input[0] == 0x10 && input[2] == 0x61 && input[7] == 0x31 && input[14] == 0x31)
        {
            return 1;
        }

        if (input.Length > 19 && (input[4] == 0x0F || input[4] == 0x03) && input[18] == 0x0D && input[19] == 0x0A)
        {
            var w = input[0] + (input[1] << 8);
            var h = input[2] + (input[3] << 8);
            return input.Length > 52 + w * h * 14 ? (byte)3 : (byte)2;
        }

        if (input.Length > 11 && input[0] == 0x0D && input[1] == 0x4C && input[7] == 0x20 && input[11] == 0x6D)
        {
            return 7;
        }

        return 0;
    }

    private static MapCollisionData LoadType0(byte[] fileBytes)
    {
        var offset = 0;
        var width = BitConverter.ToInt16(fileBytes, offset);
        offset += 2;
        var height = BitConverter.ToInt16(fileBytes, offset);
        var walkable = new bool[width, height];
        offset = 52;

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                var blocked = false;
                if ((BitConverter.ToInt16(fileBytes, offset) & 0x8000) != 0)
                {
                    blocked = true;
                }

                offset += 2;
                if ((BitConverter.ToInt16(fileBytes, offset) & 0x8000) != 0)
                {
                    blocked = true;
                }

                offset += 2;
                if ((BitConverter.ToInt16(fileBytes, offset) & 0x8000) != 0)
                {
                    blocked = true;
                }

                walkable[x, y] = !blocked;
                offset += 4;
                offset += 3;
                offset += 1;
            }
        }

        return new MapCollisionData { Width = width, Height = height, Walkable = walkable };
    }

    private static MapCollisionData LoadType1(byte[] fileBytes)
    {
        var offset = 21;
        var w = BitConverter.ToInt16(fileBytes, offset);
        offset += 2;
        var xor = BitConverter.ToInt16(fileBytes, offset);
        offset += 2;
        var h = BitConverter.ToInt16(fileBytes, offset);
        var width = w ^ xor;
        var height = h ^ xor;
        var walkable = new bool[width, height];
        offset = 54;

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                var blocked = ((BitConverter.ToInt32(fileBytes, offset) ^ 0xAA38AA38) & 0x20000000) != 0;
                offset += 6;
                if (((BitConverter.ToInt16(fileBytes, offset) ^ xor) & 0x8000) != 0)
                {
                    blocked = true;
                }

                walkable[x, y] = !blocked;
                offset += 2;
                offset += 6;
            }
        }

        return new MapCollisionData { Width = width, Height = height, Walkable = walkable };
    }

    private static MapCollisionData LoadType2(byte[] fileBytes)
    {
        var offset = 0;
        var width = BitConverter.ToInt16(fileBytes, offset);
        offset += 2;
        var height = BitConverter.ToInt16(fileBytes, offset);
        var walkable = new bool[width, height];
        offset = 52;

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                var blocked = HasWallFlag(fileBytes, ref offset);
                blocked |= HasWallFlag(fileBytes, ref offset);
                blocked |= HasWallFlag(fileBytes, ref offset);
                walkable[x, y] = !blocked;
                offset += 2;
                offset += 5;
                offset += 1;
                offset += 2;
            }
        }

        return new MapCollisionData { Width = width, Height = height, Walkable = walkable };
    }

    private static MapCollisionData LoadType3(byte[] fileBytes)
    {
        var offset = 0;
        var width = BitConverter.ToInt16(fileBytes, offset);
        offset += 2;
        var height = BitConverter.ToInt16(fileBytes, offset);
        var walkable = new bool[width, height];
        offset = 52;

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                var blocked = HasWallFlag(fileBytes, ref offset);
                blocked |= HasWallFlag(fileBytes, ref offset);
                blocked |= HasWallFlag(fileBytes, ref offset);
                walkable[x, y] = !blocked;
                offset += 2;
                offset += 12;
                offset += 1;
                offset += 17;
            }
        }

        return new MapCollisionData { Width = width, Height = height, Walkable = walkable };
    }

    private static bool HasWallFlag(byte[] fileBytes, ref int offset)
    {
        var blocked = (BitConverter.ToInt16(fileBytes, offset) & 0x8000) != 0;
        offset += 2;
        return blocked;
    }

    private static MapCollisionData LoadType100(byte[] fileBytes)
    {
        var offset = 4;
        if (fileBytes[0] != 1)
        {
            throw new InvalidDataException("Type100 仅支持版本 1");
        }

        var width = BitConverter.ToInt16(fileBytes, offset);
        offset += 2;
        var height = BitConverter.ToInt16(fileBytes, offset);
        var walkable = new bool[width, height];
        offset = 8;

        for (var x = 0; x < width; x++)
        {
            for (var y = 0; y < height; y++)
            {
                offset += 2;
                var backImage = BitConverter.ToInt32(fileBytes, offset);
                offset += 4;
                offset += 2;
                var middleImage = BitConverter.ToInt16(fileBytes, offset);
                offset += 2;
                offset += 2;
                var frontImage = BitConverter.ToInt16(fileBytes, offset);
                offset += 2;

                var blocked = (frontImage & 0x8000) != 0
                              || (backImage & 0x20000000) != 0
                              || (middleImage & 0x8000) != 0;
                walkable[x, y] = !blocked;

                offset += 14;
            }
        }

        return new MapCollisionData { Width = width, Height = height, Walkable = walkable };
    }
}
