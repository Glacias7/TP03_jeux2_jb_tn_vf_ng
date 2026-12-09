using StateMachine;
using UnityEngine;

public class EnemyShootingState : IEnemyState
{
    private Enemy _enemy;
    private float _timeUntilNextShot;
    public EnemyShootingState(Enemy enemy)
    {
        _enemy = enemy;
        _timeUntilNextShot = 0f;
    }
    public void Enter()
    {
        if (!_enemy.DetectPlayer())//When enters shooting with no players in sight, give up shooting entirely(Just to be sure)
        {
            _enemy.PopState();
        }
    }

    public void Update()
    {
        _timeUntilNextShot += Time.deltaTime;

        _enemy.FacePlayer();
        if (!_enemy.DetectPlayer())
        {
            _enemy.PushState(new EnemyChaseState(_enemy, _enemy.GetPlayerLocation()));
        }

        if (_timeUntilNextShot >= _enemy.randomShootMaxTime)
        {
            _enemy.Shoot();
            _timeUntilNextShot = 0f;
        }
    }

    public void Exit()
    {
        _enemy.ClearNavAgentDestination();
    }
}