
using StateMachine;
using UnityEngine;

public class EnemyPatrolState: IEnemyState
{
    private Enemy _enemy;
    private float _timeUntilNextPatrol;

    public EnemyPatrolState(Enemy enemy)
    {
        _enemy = enemy;
        _timeUntilNextPatrol = 0f;
    }

    public EnemyPatrolState(Enemy enemy, Vector3 destination)
    {
        _enemy = enemy;
        _timeUntilNextPatrol = 0f;
        _enemy.SetNavAgentDestination(destination);
    }
    
    public void Enter()
    {
        _enemy.GetRandomDestination();
        _enemy.SetNavAgentPatrolSpeed();
    }

    public void Update()
    {
        _timeUntilNextPatrol += Time.deltaTime;
        if (_timeUntilNextPatrol >= _enemy.patrolWaitTime)
        {
            _enemy.GetRandomDestination();
            _timeUntilNextPatrol = 0f;
        }

        if (_enemy.detectPlayer())
        {
            _enemy.PushState(new EnemyShootingState(_enemy));
        }
    }

    public void Exit()
    {
        _enemy.ClearNavAgentDestination();
    }
}