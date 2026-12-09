using StateMachine;
using UnityEngine;

public class EnemyChaseState : IEnemyState
{
    private Enemy _enemy;
    private float _timeUntilGiveUp;
    
    private Vector3 _playerLastKnowLocation;
    
    public EnemyChaseState(Enemy enemy, Vector3 playerKnownLocation)
    {
        _enemy = enemy;
        _timeUntilGiveUp = 0f;
        _playerLastKnowLocation = playerKnownLocation;
    }
    public void Enter()
    {
        _enemy.SetNavAgentDestination(_playerLastKnowLocation);
        _enemy.SetNavAgentChaseSpeed();
    }

    public void Update()
    {
        _timeUntilGiveUp += Time.deltaTime;
        if (_enemy.DetectPlayer())
        {
            _enemy.PopState();
        }
        if (_timeUntilGiveUp >= _enemy.giveUpTime)
        {
            _enemy.PopState();
        }
    }

    public void Exit()
    {
        _enemy.ClearNavAgentDestination();
    }
}