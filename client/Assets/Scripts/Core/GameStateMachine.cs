namespace Game.Core
{
    /// <summary>Drives top-level app flow by swapping one active IGameState at a time.</summary>
    public class GameStateMachine
    {
        public IGameState CurrentState { get; private set; }

        public void ChangeState(IGameState newState)
        {
            CurrentState?.Exit();
            CurrentState = newState;
            CurrentState?.Enter();
        }
    }
}
