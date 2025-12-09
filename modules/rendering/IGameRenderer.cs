using tanks_xyz.state;

namespace tanks_xyz.modules.rendering
{
    internal interface IGameRenderer
    {
        int Width { get; }
        int Height { get; }

        void DrawFrame(GameState state);
        void Clear();
        void DrawTextScreen(string text);
    }
}