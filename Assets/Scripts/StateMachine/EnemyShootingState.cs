using StateMachine;
using UnityEngine;

public class EnemyShootingState : IEnemyState
{
    private Enemy _enemy;
    private float _timeUntilNextShot;
    private float _timeUntilChase;
    public EnemyShootingState(Enemy enemy)
    {
        _enemy = enemy;
        float _timeUntilNextShot = 0f;
        float _timeUntilChase = 0f;
    }
    public void Enter()
    {
    }

    public void Update()
    {
        _enemy.FacePlayer();
    }

    public void Exit()
    {
        throw new System.NotImplementedException();
    }
}