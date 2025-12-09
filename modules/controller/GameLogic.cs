using tanks_xyz.modules.input;
using tanks_xyz.modules.rendering;
using tanks_xyz.state;
using tanks_xyz.tools;

namespace tanks_xyz.modules.controller
{
    internal class GameLogic
    {
        private readonly GameState _state;
        private readonly IGameRenderer _renderer;
        private readonly UnitsController _units;
        private readonly IMapGenerator _mapGenerator;
        private bool _isGameOver = false;
        private readonly Random _random = new();
        private int _currentLevel = 1;

        private bool _isShowingLevelIntro = false;
        private float _levelIntroTimer = 0f;
        private const float LevelIntroDuration = 2f;

        private float _gameOverTimer = 0f;
        private const float GameOverScreenTime = 2f;

        public GameLogic(IGameRenderer renderer, IMapGenerator mapGenerator)
        {
            _state = new GameState();
            _renderer = renderer;
            _units = new UnitsController(_state);
            _mapGenerator = mapGenerator;

            StartLevel(1);
        }

        public void HandleMove(Direction direction)
        {
            _units.MovePlayer(direction);
        }

        public void HandleFire()
        {
            _units.PlayerShoot();
        }

        public void InitializeInput(Input input)
        {
            var inputHandler = new InputHandler(this);
            input.Subscribe(inputHandler, inputHandler);
        }

        private void StartLevel(int level)
        {
            _currentLevel = level;
            _isGameOver = false;

            var map = _mapGenerator.GenerateMap(_currentLevel);

            int enemyCount = _currentLevel + 1;

            _state.LoadGeneratedMap(map, level: _currentLevel, enemyCount: enemyCount);

            _isShowingLevelIntro = true;
            _levelIntroTimer = LevelIntroDuration;
        }

        public void Update(float deltaTime)
        {
            if (_isShowingLevelIntro)
            {
                _levelIntroTimer -= deltaTime;
                if (_levelIntroTimer <= 0f)
                {
                    _isShowingLevelIntro = false;
                }

                return;
            }

            if (_isGameOver)
            {
                _gameOverTimer -= deltaTime;
                if (_gameOverTimer <= 0f)
                {
                    StartLevel(1);
                }

                return;
            }

            _units.UpdateEnemies(deltaTime);
            _state.UpdateBullets();

            if (_state.Player == null || !_state.Player.IsAlive)
            {
                _isGameOver = true;
                _gameOverTimer = GameOverScreenTime;
                return;
            }

            if (_state.AreAllEnemiesDead)
            {
                StartLevel(_currentLevel + 1);
                return;
            }
        }

        public void DrawNewState(float deltaTime)
        {
            Update(deltaTime);

            if (_isShowingLevelIntro)
            {
                _renderer.Clear();
                _renderer.DrawTextScreen($"Уровень {_currentLevel}");
                return;
            }

            if (_isGameOver)
            {
                _renderer.Clear();
                _renderer.DrawTextScreen("Конец игры =(");
                return;
            }

            _renderer.Clear();
            _renderer.DrawFrame(_state);
        }
    }
}
