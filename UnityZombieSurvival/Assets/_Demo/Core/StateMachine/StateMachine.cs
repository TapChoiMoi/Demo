namespace Demo.Core.StateMachine
{
    public class StateMachine
    {
        IState current;

        public void SetState(IState next)
        {
            current?.Exit();
            current = next;
            current?.Enter();
        }

        public void Update()
        {
            current?.Update();
        }
    }
}

