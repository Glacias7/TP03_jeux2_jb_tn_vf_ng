using Unity.VisualScripting;

namespace StateMachine
{
    public interface IEnemyState
    {
        public void Enter();
        public void Update();
        public void Exit();
    }
}