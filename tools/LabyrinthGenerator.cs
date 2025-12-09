using System;
using tanks_xyz.state;

namespace tanks_xyz.tools
{
    internal static class LabyrinthGenerator
    {
        private static readonly Random _random = new();
        public static void AddWallSegment(CellType[,] cells, int startX, int startY)
        {
            int width = cells.GetLength(0);
            int height = cells.GetLength(1);

            int length = _random.Next(3, 7);

            int dir = _random.Next(0, 4);

            int x = startX;
            int y = startY;

            for (int i = 0; i < length; i++)
            {
                if (x <= 0 || x >= width - 1 || y <= 0 || y >= height - 1)
                    break;

                if (cells[x, y] == CellType.Water)
                    break;

                if (cells[x, y] == CellType.Empty)
                    cells[x, y] = CellType.Wall;

                if (_random.NextDouble() < 0.3)
                {
                    dir = TurnDirection90(dir);
                }

                (x, y) = StepInDirection(x, y, dir);
            }
        }

        private static (int x, int y) StepInDirection(int x, int y, int dir)
        {
            return dir switch
            {
                0 => (x, y - 1),
                1 => (x, y + 1),
                2 => (x - 1, y),
                3 => (x + 1, y),
                _ => (x, y)
            };
        }

        private static int TurnDirection90(int dir)
        {
            return dir switch
            {
                0 or 1 => _random.Next(0, 2) == 0 ? 2 : 3,
                2 or 3 => _random.Next(0, 2) == 0 ? 0 : 1,
                _ => dir
            };
        }

        public static void FillMazePatch(
            CellType[,] cells,
            int x0, int y0,
            int w, int h,
            int? entryX = null,
            int? entryY = null)
        {
            int mapWidth = cells.GetLength(0);
            int mapHeight = cells.GetLength(1);

            if (w < 3 || h < 3)
                return;

            if (x0 < 1) x0 = 1;
            if (y0 < 1) y0 = 1;
            if (x0 + w >= mapWidth - 1) w = (mapWidth - 1) - x0;
            if (y0 + h >= mapHeight - 1) h = (mapHeight - 1) - y0;
            if (w < 3 || h < 3)
                return;

            if ((w & 1) == 0) w--;
            if ((h & 1) == 0) h--;
            if (w < 3 || h < 3)
                return;

            int cellsW = (w - 1) / 2;
            int cellsH = (h - 1) / 2;

            bool[,] visited = new bool[cellsW, cellsH];

            bool hasEntry = entryX.HasValue && entryY.HasValue;

            for (int x = x0; x < x0 + w; x++)
            {
                for (int y = y0; y < y0 + h; y++)
                {
                    if (cells[x, y] == CellType.Water)
                        continue;

                    if (hasEntry && x == entryX.Value && y == entryY.Value)
                        continue;

                    cells[x, y] = CellType.Wall;
                }
            }

            if (hasEntry &&
                entryX.Value >= x0 && entryX.Value < x0 + w &&
                entryY.Value >= y0 && entryY.Value < y0 + h &&
                cells[entryX.Value, entryY.Value] != CellType.Water)
            {
                cells[entryX.Value, entryY.Value] = CellType.Empty;
            }

            int startCx;
            int startCy;

            if (hasEntry)
            {
                int localX = entryX.Value - (x0 + 1);
                int localY = entryY.Value - (y0 + 1);

                startCx = localX / 2;
                startCy = localY / 2;

                if (startCx < 0) startCx = 0;
                if (startCx >= cellsW) startCx = cellsW - 1;
                if (startCy < 0) startCy = 0;
                if (startCy >= cellsH) startCy = cellsH - 1;
            }
            else
            {
                startCx = _random.Next(cellsW);
                startCy = _random.Next(cellsH);
            }

            var stack = new System.Collections.Generic.Stack<(int cx, int cy)>();
            stack.Push((startCx, startCy));
            visited[startCx, startCy] = true;

            (int gx, int gy) CellToMap(int cx, int cy)
            {
                int gx = x0 + 1 + cx * 2;
                int gy = y0 + 1 + cy * 2;
                return (gx, gy);
            }

            while (stack.Count > 0)
            {
                var (cx, cy) = stack.Peek();

                var dirs = new (int dx, int dy)[]
                {
                      (1, 0),
                      (-1, 0),
                      (0, 1),
                      (0, -1)
                };

                for (int i = 0; i < dirs.Length; i++)
                {
                    int j = _random.Next(i, dirs.Length);
                    (dirs[i], dirs[j]) = (dirs[j], dirs[i]);
                }

                bool moved = false;

                foreach (var (dx, dy) in dirs)
                {
                    int nx = cx + dx;
                    int ny = cy + dy;

                    if (nx < 0 || nx >= cellsW || ny < 0 || ny >= cellsH)
                        continue;

                    if (visited[nx, ny])
                        continue;

                    var (gx1, gy1) = CellToMap(cx, cy);
                    var (gx2, gy2) = CellToMap(nx, ny);

                    int wallX = (gx1 + gx2) / 2;
                    int wallY = (gy1 + gy2) / 2;

                    if (cells[gx1, gy1] != CellType.Water)
                        cells[gx1, gy1] = CellType.Empty;

                    if (cells[wallX, wallY] != CellType.Water)
                        cells[wallX, wallY] = CellType.Empty;

                    if (cells[gx2, gy2] != CellType.Water)
                        cells[gx2, gy2] = CellType.Empty;

                    visited[nx, ny] = true;
                    stack.Push((nx, ny));
                    moved = true;
                    break;
                }

                if (!moved)
                {
                    stack.Pop();
                }
            }
        }
    }


}
