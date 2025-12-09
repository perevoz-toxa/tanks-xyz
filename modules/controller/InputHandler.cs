using tanks_xyz.modules.input;
using tanks_xyz.state;

namespace tanks_xyz.modules.controller
{
    internal class InputHandler : IArrowHandler, IFireHandler
    {
        private readonly GameLogic _logic;

        public InputHandler(GameLogic logic)
        {
            _logic = logic;
        }

        public void OnArrowDown()
        {
            _logic.HandleMove(Direction.Down);
        }

        public void OnArrowLeft()
        {
            _logic.HandleMove(Direction.Left);
        }

        public void OnArrowRight()
        {
            _logic.HandleMove(Direction.Right);
        }

        public void OnArrowUp()
        {
            _logic.HandleMove(Direction.Up);
        }

        public void OnFire()
        {
            _logic.HandleFire();
        }
    }
}