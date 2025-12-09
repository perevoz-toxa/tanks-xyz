namespace tanks_xyz.state
{
    public class Tank
    {
        public TankType Type { get; }
        public int X { get; set; }
        public int Y { get; set; }
        public Direction Direction { get; set; }
        public bool IsAlive { get; private set; } = true;
        public int Health { get; private set; } = 1;

        public float MoveCooldown { get; set; }
        public float FireCooldown { get; set; }

        public Tank(TankType type, int x, int y, Direction direction, int health = 1)
        {
            Type = type;
            X = x;
            Y = y;
            Direction = direction;
            Health = health;
        }

        public void ApplyDamage(int amount)
        {
            if (!IsAlive)
                return;

            Health -= amount;
            if (Health <= 0)
            {
                Health = 0;
                IsAlive = false;
            }
        }
    }
}
