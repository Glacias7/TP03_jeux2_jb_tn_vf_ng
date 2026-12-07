using StateMachine;
using UnityEngine;

public class EnemyChaseState : IEnemyState
{
    private Enemy _enemy;
    private float _timeUntilNextShot;
    private float _timeUntilChase;
    private Vector3 _playerLastKnowLocation;
    
    public EnemyChaseState(Enemy enemy, Vector3 playerKnownLocation)
    {
        _enemy = enemy;
        float _timeUntilNextShot = 0f;
        float _timeUntilChase = 0f;
    }
    public void Enter()
    {
        _enemy.SetNavAgentDestination(_playerLastKnowLocation);
    }

    public void Update()
    {
        if (_enemy.detectPlayer())
        {
            _enemy.PopState();
        }
    }

    public void Exit()
    {
        _enemy.ClearNavAgentDestination();
    }
}