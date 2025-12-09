using System.Collections.Generic;

namespace tanks_xyz.state
{
    public class GameState
    {
        public GameMap Map { get; private set; }

        public Tank Player { get; private set; }
        public List<Tank> Enemies { get; } = new();
        public List<Bullet> Bullets { get; } = new();

        public int Level { get; private set; } = 1;

        private int[,] _wallHealth;

        public void LoadGeneratedMap(GameMap map, int level, int enemyCount)
        {
            Map = map;
            Level = level;

            InitWallHealth();
            InitPlayer();
            InitEnemies(enemyCount);
            Bullets.Clear();
        }

        private void InitWallHealth()
        {
            _wallHealth = new int[Map.Width, Map.Height];

            for (int x = 0; x < Map.Width; x++)
            {
                for (int y = 0; y < Map.Height; y++)
                {
                    if (Map.GetCell(x, y) == CellType.Wall)
                    {
                        _wallHealth[x, y] = 3;
                    }
                }
            }
        }

        private void InitPlayer()
        {
            for (int y = 0; y < Map.Height; y++)
            {
                for (int x = 0; x < Map.Width; x++)
                {
                    if (Map.GetCell(x, y) == CellType.Empty)
                    {
                        Player = new Tank(TankType.Player, x, y, Direction.Up, health: 3);
                        return;
                    }
                }
            }
        }

        private void InitEnemies(int enemyCount)
        {
            Enemies.Clear();
            int added = 0;

            for (int y = Map.Height - 1; y >= 0 && added < enemyCount; y--)
            {
                for (int x = Map.Width - 1; x >= 0 && added < enemyCount; x--)
                {
                    if (Map.GetCell(x, y) == CellType.Empty)
                    {
                        Enemies.Add(new Tank(TankType.Enemy, x, y, Direction.Down, health: 1));
                        added++;
                    }
                }
            }
        }

        public bool AreAllEnemiesDead
        {
            get
            {
                foreach (var enemy in Enemies)
                {
                    if (enemy.IsAlive)
                        return false;
                }

                return true;
            }
        }

        public int GetWallHealth(int x, int y)
        {
            if (_wallHealth == null)
                return 0;

            if (x < 0 || x >= Map.Width || y < 0 || y >= Map.Height)
                return 0;

            return _wallHealth[x, y];
        }

        public (int x, int y) NextCell(int x, int y, Direction dir)
        {
            return dir switch
            {
                Direction.Left => (x - 1, y),
                Direction.Right => (x + 1, y),
                Direction.Up => (x, y - 1),
                Direction.Down => (x, y + 1),
                _ => (x, y)
            };
        }

        public bool CanMoveTo(int x, int y)
        {
            var cell = Map.GetCell(x, y);
            if (cell != CellType.Empty)
                return false;

            if (Player != null && Player.IsAlive &&
                Player.X == x && Player.Y == y)
            {
                return false;
            }

            foreach (var enemy in Enemies)
            {
                if (!enemy.IsAlive)
                    continue;

                if (enemy.X == x && enemy.Y == y)
                    return false;
            }

            return true;
        }

        public void UpdateBullets()
        {
            for (int i = Bullets.Count - 1; i >= 0; i--)
            {
                var bullet = Bullets[i];

                if (!bullet.IsActive)
                {
                    Bullets.RemoveAt(i);
                    continue;
                }

                var (nx, ny) = NextCell(bullet.X, bullet.Y, bullet.Direction);

                if (nx < 0 || nx >= Map.Width || ny < 0 || ny >= Map.Height)
                {
                    Bullets.RemoveAt(i);
                    continue;
                }

                var cell = Map.GetCell(nx, ny);

                if (cell == CellType.Wall)
                {
                    ApplyWallDamage(nx, ny, 1);
                    Bullets.RemoveAt(i);
                    continue;
                }

                if (TryHitTank(nx, ny, bullet.Owner))
                {
                    Bullets.RemoveAt(i);
                    continue;
                }

                bullet.X = nx;
                bullet.Y = ny;
            }
        }

        private void SetCellToEmpty(int x, int y)
        {
            if (Map == null)
                return;

            Map.SetCell(x, y, CellType.Empty);
        }

        private void ApplyWallDamage(int x, int y, int amount)
        {
            if (_wallHealth == null)
                return;

            if (x < 0 || x >= Map.Width || y < 0 || y >= Map.Height)
                return;

            if (_wallHealth[x, y] <= 0)
                return;

            _wallHealth[x, y] -= amount;
            if (_wallHealth[x, y] <= 0)
            {
                _wallHealth[x, y] = 0;
                SetCellToEmpty(x, y);
            }
        }

        private bool TryHitTank(int x, int y, TankType owner)
        {
            if (Player != null && Player.IsAlive && owner != TankType.Player)
            {
                if (Player.X == x && Player.Y == y)
                {
                    Player.ApplyDamage(1);
                    return true;
                }
            }

            if (owner == TankType.Player)
            {
                foreach (var enemy in Enemies)
                {
                    if (enemy.IsAlive && enemy.X == x && enemy.Y == y)
                    {
                        enemy.ApplyDamage(1);
                        return true;
                    }
                }
            }

            return false;
        }

        public void MovePlayer(Direction direction)
        {
            if (Player == null || !Player.IsAlive)
                return;

            if (Player.Direction != direction)
            {
                Player.Direction = direction;
                return;
            }

            var (nx, ny) = NextCell(Player.X, Player.Y, direction);

            if (CanMoveTo(nx, ny))
            {
                Player.X = nx;
                Player.Y = ny;
            }
        }

        public void PlayerShoot()
        {
            if (Player == null || !Player.IsAlive)
                return;

            Bullets.Add(new Bullet(Player.X, Player.Y, Player.Direction, TankType.Player));
        }
    }
}
