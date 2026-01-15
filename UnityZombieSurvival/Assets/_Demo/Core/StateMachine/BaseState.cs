namespace Demo.Core.StateMachine
{
    public interface IState
    {
        void Enter();
        void Update();
        void Exit();
    }
}

