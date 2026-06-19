namespace GameLogic.Map
{
    /// <summary>
    /// 地图格子信息（从水晶 MapCode 精简，占位阶段不解析 .map 文件）。
    /// </summary>
    public sealed class MapCellInfo
    {
        public bool Walkable = true;
        public bool FishingCell;
    }

    /// <summary>
    /// 地图数据加载器，参考水晶三端 MapCode.MapReader。
    /// </summary>
    public sealed class MapLoader
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public MapCellInfo[,] Cells { get; private set; } = null!;

        public void LoadPlaceholder(int width, int height)
        {
            Width = width;
            Height = height;
            Cells = new MapCellInfo[width, height];
            for (var x = 0; x < width; x++)
            {
                for (var y = 0; y < height; y++)
                {
                    var cell = new MapCellInfo();
                    cell.Walkable = x > 0 && y > 0 && x < width - 1 && y < height - 1;
                    Cells[x, y] = cell;
                }
            }
        }

        public bool IsWalkable(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
            {
                return false;
            }

            return Cells[x, y].Walkable;
        }
    }
}
