
using System.Collections;
using StateMachine;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolState: IEnemyState
{
    private Enemy enemy;
    private float timeUntilNextPatrol;

    public EnemyPatrolState(Enemy enemy)
    {
        this.enemy = enemy;
        timeUntilNextPatrol = 0f;
    }
    
    public void Enter()
    {
        enemy.GetRandomDestination();
    }

    public void Update()
    {
        timeUntilNextPatrol += Time.deltaTime;
        if (timeUntilNextPatrol >= enemy.patrolWaitTime)
        {
            enemy.GetRandomDestination();
            timeUntilNextPatrol = 0f;
        }

        if (enemy.detectPlayer())
        {
            enemy.PushState(new EnemyShootingState(enemy));
        }
    }

    public void Exit()
    {
        enemy.ClearNavAgentPath();
    }
}