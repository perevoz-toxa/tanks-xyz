using System;
using System.IO;
using System.Text.Json;
using tanks_xyz.state;

namespace tanks_xyz.tools
{
    internal class MapGenerator : IMapGenerator
    {
        private class WaterMapDefinition
        {
            public int[] Size { get; set; } = Array.Empty<int>();
            public int[][] Water { get; set; } = Array.Empty<int[]>();
        }

        private readonly Random _random = new();

        public GameMap GenerateMap(int level)
        {
            var baseDir = AppContext.BaseDirectory;
            var mapsDir = Path.Combine(baseDir, "resources", "waterMaps");

            var mapFiles = Directory.GetFiles(mapsDir, "*.json", SearchOption.TopDirectoryOnly);
            if (mapFiles.Length == 0)
                throw new InvalidOperationException($"No water map files found in '{mapsDir}'.");

            int index = _random.Next(mapFiles.Length);
            var waterMapPath = mapFiles[index];

            return GenerateFromWaterMap(waterMapPath);
        }

        private GameMap GenerateFromWaterMap(string jsonPath)
        {
            var json = File.ReadAllText(jsonPath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var data = JsonSerializer.Deserialize<WaterMapDefinition>(json, options)
                       ?? throw new InvalidOperationException("Failed to parse water map json.");

            if (data.Size == null || data.Size.Length != 2)
                throw new InvalidOperationException("Water map 'size' must have exactly 2 numbers.");

            int width = data.Size[0];
            int height = data.Size[1];

            var cells = new CellType[width, height];

            for (int x = 0; x < width; x++)
                for (int y = 0; y < height; y++)
                    cells[x, y] = CellType.Empty;

            for (int x = 0; x < width; x++)
            {
                cells[x, 0] = CellType.Wall;
                cells[x, height - 1] = CellType.Wall;
            }

            for (int y = 0; y < height; y++)
            {
                cells[0, y] = CellType.Wall;
                cells[width - 1, y] = CellType.Wall;
            }

            if (data.Water != null)
            {
                foreach (var coord in data.Water)
                {
                    if (coord == null || coord.Length != 2)
                        continue;

                    int x = coord[0];
                    int y = coord[1];

                    if (x <= 0 || x >= width - 1 || y <= 0 || y >= height - 1)
                        continue; 

                    cells[x, y] = CellType.Water;
                }
            }

            GenerateWalls(cells);

            return new GameMap(cells);
        }

        private void GenerateWalls(CellType[,] cells)
        {
            int width = cells.GetLength(0);
            int height = cells.GetLength(1);

            bool[,] nearWater = new bool[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (cells[x, y] != CellType.Water)
                        continue;

                    MarkNearWater(nearWater, x, y, width, height, radius: 2);
                }
            }

            for (int x = 1; x < width - 1; x++)
            {
                for (int y = 1; y < height - 1; y++)
                {
                    if (cells[x, y] != CellType.Empty)
                        continue;

                    if (!nearWater[x, y])
                        continue;

                    double startProb = 0.15;

                    if (_random.NextDouble() < startProb)
                    {
                        int patchW = _random.Next(11, 16); 
                        int patchH = _random.Next(11, 16); 

                        int x0 = x - patchW / 2;
                        int y0 = y - patchH / 2;

                        LabyrinthGenerator.FillMazePatch(cells, x0, y0, patchW, patchH, x, y);
                    }
                }
            }

            for (int x = 2; x < width - 2; x++)
            {
                for (int y = 2; y < height - 2; y++)
                {
                    if (cells[x, y] != CellType.Empty)
                        continue;

                    if (nearWater[x, y])
                        continue;

                    double startProb = 0.05;

                    if (_random.NextDouble() < startProb)
                    {
                        int patchW = _random.Next(2, 5);
                        int patchH = _random.Next(2, 5);

                        int x0 = x - patchW / 2;
                        int y0 = y - patchH / 2;

                        LabyrinthGenerator.FillMazePatch(cells, x0, y0, patchW, patchH, x, y);
                    }
                }
            }
        }

        private static void MarkNearWater(bool[,] nearWater, int cx, int cy, int width, int height, int radius)
        {
            for (int dx = -radius; dx <= radius; dx++)
            {
                for (int dy = -radius; dy <= radius; dy++)
                {
                    int x = cx + dx;
                    int y = cy + dy;

                    if (x < 0 || x >= width || y < 0 || y >= height)
                        continue;

                    nearWater[x, y] = true;
                }
            }
        }
    }
}
