using System;
using tanks_xyz.state;

namespace tanks_xyz.modules.controller
{
    internal class UnitsController
    {
        private readonly GameState _state;
        private readonly Random _random = new();

        public UnitsController(GameState state)
        {
            _state = state;
        }

        public void MovePlayer(Direction direction)
        {
            _state.MovePlayer(direction);
        }

        public void PlayerShoot()
        {
            _state.PlayerShoot();
        }

        public void UpdateEnemies(float deltaTime)
        {
            if (_state.Player == null || !_state.Player.IsAlive)
                return;

            foreach (var enemy in _state.Enemies)
            {
                if (!enemy.IsAlive)
                    continue;

                enemy.MoveCooldown -= deltaTime;
                enemy.FireCooldown -= deltaTime;

                if (TryEnemyShootAtPlayer(enemy))
                    continue;

                if (enemy.MoveCooldown <= 0f)
                {
                    enemy.MoveCooldown = 0.4f + (float)_random.NextDouble() * 0.4f;

                    var dir = (Direction)_random.Next(0, 4);
                    var (nx, ny) = _state.NextCell(enemy.X, enemy.Y, dir);

                    if (_state.CanMoveTo(nx, ny))
                    {
                        enemy.Direction = dir;
                        enemy.X = nx;
                        enemy.Y = ny;
                    }
                    else
                    {
                        enemy.Direction = dir;
                    }
                }
            }
        }

        private bool TryEnemyShootAtPlayer(Tank enemy)
        {
            var player = _state.Player;
            var map = _state.Map;

            if (player == null || !player.IsAlive || map == null)
                return false;

            if (enemy.FireCooldown > 0f)
                return false;

            if (enemy.X != player.X && enemy.Y != player.Y)
                return false;

            int dx = Math.Sign(player.X - enemy.X);
            int dy = Math.Sign(player.Y - enemy.Y);

            int x = enemy.X;
            int y = enemy.Y;

            while (true)
            {
                x += dx;
                y += dy;

                if (x == player.X && y == player.Y)
                    break;

                var cell = map.GetCell(x, y);
                if (cell == CellType.Wall)
                    return false;
            }

            Direction shootDir;
            if (dx > 0) shootDir = Direction.Right;
            else if (dx < 0) shootDir = Direction.Left;
            else if (dy > 0) shootDir = Direction.Down;
            else shootDir = Direction.Up;

            enemy.Direction = shootDir;
            _state.Bullets.Add(new Bullet(enemy.X, enemy.Y, shootDir, TankType.Enemy));

            enemy.FireCooldown = 1.0f + (float)_random.NextDouble() * 0.8f;

            return true;
        }
    }
}
