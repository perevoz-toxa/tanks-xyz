using System;
using tanks_xyz.modules.rendering;
using tanks_xyz.state;

namespace tanks_xyz.modules.rendering.console
{
    internal class ConsoleGameRenderer : IGameRenderer
    {
        private const int TileWidth = 2;
        private const int TileHeight = 2;

        public int Width => _curr.width;
        public int Height => _curr.height;

        private readonly ConsoleRenderer _buffer0;
        private readonly ConsoleRenderer _buffer1;

        private ConsoleRenderer _prev;
        private ConsoleRenderer _curr;

        private readonly ConsoleColor[] _palette;

        public ConsoleGameRenderer(ConsoleColor[] palette)
        {
            _palette = palette;

            _buffer0 = new ConsoleRenderer(palette);
            _buffer1 = new ConsoleRenderer(palette);

            _buffer0.bgColor = ConsoleColor.Black;
            _buffer1.bgColor = ConsoleColor.Black;

            _prev = _buffer0;
            _curr = _buffer1;
        }

        public void Clear()
        {
            _curr.Clear();
        }

        public void DrawFrame(GameState state)
        {
            _curr.Clear();

            if (state.Map != null)
            {
                DrawMap(state);
            }

            if (state.Player != null && state.Player.IsAlive)
            {
                DrawTank(state.Player, isPlayer: true);
            }

            foreach (var enemy in state.Enemies)
            {
                if (enemy.IsAlive)
                    DrawTank(enemy, isPlayer: false);
            }

            foreach (var bullet in state.Bullets)
            {
                DrawBullet(bullet);
            }

            if (!_curr.Equals(_prev))
                _curr.Render();

            var tmp = _prev;
            _prev = _curr;
            _curr = tmp;
        }

        public void DrawTextScreen(string text)
        {
            _curr.Clear();

            var textHalfLength = text.Length / 2;
            var textY = _curr.height / 2;
            var textX = _curr.width / 2 - textHalfLength;

            _curr.DrawString(text, textX, textY, _palette[3]);

            if (!_curr.Equals(_prev))
                _curr.Render();

            var tmp = _prev;
            _prev = _curr;
            _curr = tmp;
        }

        private void DrawMap(GameState state)
        {
            var map = state.Map;

            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    int sx = x * TileWidth;
                    int sy = y * TileHeight;

                    var cell = map.GetCell(x, y);
                    switch (cell)
                    {
                        case CellType.Wall:
                            int hp = state.GetWallHealth(x, y);
                            char wallChar = hp switch
                            {
                                >= 3 => '▓',
                                2 => '▒',
                                1 => '░',
                                _ => '▓'
                            };

                            FillCellBlock(sx, sy, wallChar, 1);
                            break;

                        case CellType.Water:
                            FillCellBlock(sx, sy, '≈', 2);
                            break;

                        case CellType.Empty:
                            break;
                    }
                }
            }
        }

        private void DrawTank(Tank tank, bool isPlayer)
        {
            byte colorIndex = isPlayer ? (byte)3 : (byte)4;

            int sx = tank.X * TileWidth;
            int sy = tank.Y * TileHeight;

            char bodySymbol = isPlayer ? '■' : '▒';
            FillCellBlock(sx, sy, bodySymbol, colorIndex);

            char gunSymbol = isPlayer ? '▓' : '░';
            switch (tank.Direction)
            {
                case Direction.Up:
                    _curr.SetPixel(sx + 0, sy, gunSymbol, colorIndex);
                    break;
                case Direction.Down:
                    _curr.SetPixel(sx + 0, sy + TileHeight - 1, gunSymbol, colorIndex);
                    break;
                case Direction.Left:
                    _curr.SetPixel(sx, sy + 0, gunSymbol, colorIndex);
                    break;
                case Direction.Right:
                    _curr.SetPixel(sx + TileWidth - 1, sy + 0, gunSymbol, colorIndex);
                    break;
            }
        }

        private void DrawBullet(Bullet bullet)
        {
            char symbol = '*';
            byte colorIndex = bullet.Owner == TankType.Player ? (byte)5 : (byte)6;

            int sx = bullet.X * TileWidth;
            int sy = bullet.Y * TileHeight;

            _curr.SetPixel(sx, sy, symbol, colorIndex);
        }

        private void FillCellBlock(int sx, int sy, char symbol, byte colorIndex)
        {
            for (int dy = 0; dy < TileHeight; dy++)
            {
                for (int dx = 0; dx < TileWidth; dx++)
                {
                    _curr.SetPixel(sx + dx, sy + dy, symbol, colorIndex);
                }
            }
        }
    }
}
