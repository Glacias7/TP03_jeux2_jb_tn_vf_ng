using Unity.VisualScripting;

namespace StateMachine
{
    public interface IEnemyState
    {
        public void Start();
        public void Update();
        public void End();
    }
}