using Game.UI;

namespace Game.Core.States
{
    public class SummonState : IGameState
    {
        private readonly SummonScreenController _ui;
        private readonly GameContext _context;

        public SummonState(SummonScreenController ui, GameContext context)
        {
            _ui = ui;
            _context = context;
        }

        public void Enter() => _ui.Show(_context);
        public void Exit() => _ui.Hide();
    }
}
