namespace tanks_xyz.modules.input
{
    internal abstract class Input
    {
        public abstract void Subscribe(IArrowHandler arrowHandler, IFireHandler fireHandler);
        public abstract void Update();
    }
}