namespace Game.Core
{
    /// <summary>A top-level app state (MainMenu, CampaignMap, Battle, ...).</summary>
    public interface IGameState
    {
        void Enter();
        void Exit();
    }
}
