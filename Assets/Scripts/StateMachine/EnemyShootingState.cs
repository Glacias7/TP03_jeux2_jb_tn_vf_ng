using StateMachine;
using UnityEngine;

public class EnemyShootingState : IEnemyState
{
    private Enemy _enemy;
    private float _timeUntilNextShot;
    private float _timeUntilGiveUp;
    public EnemyShootingState(Enemy enemy)
    {
        _enemy = enemy;
        float _timeUntilNextShot = 0f;
        float _timeUntilGiveUp = 0f;
    }
    public void Enter()
    {
    }

    public void Update()
    {
        _timeUntilGiveUp += Time.deltaTime;

        _enemy.FacePlayer();
        if (!_enemy.detectPlayer())
        {
            _enemy.PushState(new EnemyChaseState(_enemy, _enemy.getPlayerLocation()));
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