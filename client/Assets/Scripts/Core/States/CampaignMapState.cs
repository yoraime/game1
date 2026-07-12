using Game.UI;

namespace Game.Core.States
{
    public class CampaignMapState : IGameState
    {
        private readonly CampaignMapController _ui;
        private readonly GameContext _context;

        public CampaignMapState(CampaignMapController ui, GameContext context)
        {
            _ui = ui;
            _context = context;
        }

        public void Enter() => _ui.Show(_context);
        public void Exit() => _ui.Hide();
    }
}
