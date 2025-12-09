using System;
using tanks_xyz.modules.input;

namespace tanks_xyz.modules.input.console
{
    internal class ConsoleInput : Input
    {
        private IArrowHandler? _arrowHandler;
        private IFireHandler? _fireHandler;

        public override void Subscribe(IArrowHandler arrowHandler, IFireHandler fireHandler)
        {
            _arrowHandler = arrowHandler;
            _fireHandler = fireHandler;
        }

        public override void Update()
        {
            while (Console.KeyAvailable)
            {
                var key = Console.ReadKey(true);

                switch (key.Key)
                {
                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        _arrowHandler?.OnArrowUp();
                        break;
                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        _arrowHandler?.OnArrowDown();
                        break;
                    case ConsoleKey.LeftArrow:
                    case ConsoleKey.A:
                        _arrowHandler?.OnArrowLeft();
                        break;
                    case ConsoleKey.RightArrow:
                    case ConsoleKey.D:
                        _arrowHandler?.OnArrowRight();
                        break;
                    case ConsoleKey.Spacebar:
                    case ConsoleKey.Enter:
                        _fireHandler?.OnFire();
                        break;
                }
            }
        }
    }
}