using Game.UI;

namespace Game.Core.States
{
    public class MainMenuState : IGameState
    {
        private readonly MainMenuController _ui;
        private readonly GameContext _context;

        public MainMenuState(MainMenuController ui, GameContext context)
        {
            _ui = ui;
            _context = context;
        }

        public void Enter() => _ui.Show(_context);
        public void Exit() => _ui.Hide();
    }
}
