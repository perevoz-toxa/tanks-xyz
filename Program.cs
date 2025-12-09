using System.Text;
using tanks_xyz.modules.controller;
using tanks_xyz.modules.input;
using tanks_xyz.modules.input.console;
using tanks_xyz.modules.rendering;
using tanks_xyz.modules.rendering.console;
using tanks_xyz.tools;

namespace tanks_xyz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Input input = new ConsoleInput();

            var palette = new[]
            {
                ConsoleColor.Black,
                ConsoleColor.DarkGray,
                ConsoleColor.Blue,
                ConsoleColor.Green,
                ConsoleColor.Red,
                ConsoleColor.Yellow,
                ConsoleColor.Cyan
            };

            IGameRenderer renderer = new ConsoleGameRenderer(palette);
            IMapGenerator mapGenerator = new MapGenerator();
            GameLogic gameLogic = new GameLogic(renderer, mapGenerator);
            gameLogic.InitializeInput(input);

            var lastFrameTime = DateTime.Now;

            while (true)
            {
                input.Update();
                var frameStartTime = DateTime.Now;
                float deltaTime = (float)(frameStartTime - lastFrameTime).TotalSeconds;
                gameLogic.DrawNewState(deltaTime);
                lastFrameTime = frameStartTime;
            }
        }
    }
}
