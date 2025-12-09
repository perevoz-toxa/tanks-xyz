namespace tanks_xyz.state
{
    public class GameMap
    {
        public int Width { get; }
        public int Height { get; }

        private readonly CellType[,] _cells;

        public GameMap(CellType[,] cells)
        {
            _cells = cells;
            Width = cells.GetLength(0);
            Height = cells.GetLength(1);
        }

        public CellType GetCell(int x, int y)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return CellType.Wall;

            return _cells[x, y];
        }

        public void SetCell(int x, int y, CellType type)
        {
            if (x < 0 || x >= Width || y < 0 || y >= Height)
                return;

            _cells[x, y] = type;
        }
    }
}
