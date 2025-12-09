namespace tanks_xyz.state
{
    public class Bullet
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Direction Direction { get; set; }
        public TankType Owner { get; }

        public bool IsActive { get; set; } = true;

        public Bullet(int x, int y, Direction direction, TankType owner)
        {
            X = x;
            Y = y;
            Direction = direction;
            Owner = owner;
        }
    }
}