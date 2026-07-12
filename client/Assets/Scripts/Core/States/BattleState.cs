using Game.UI;

namespace Game.Core.States
{
    public class BattleState : IGameState
    {
        private readonly BattleScreenController _ui;
        private readonly GameContext _context;
        private readonly string _stageId;

        public BattleState(BattleScreenController ui, GameContext context, string stageId)
        {
            _ui = ui;
            _context = context;
            _stageId = stageId;
        }

        public void Enter() => _ui.Show(_context, _stageId);
        public void Exit() => _ui.Hide();
    }
}
