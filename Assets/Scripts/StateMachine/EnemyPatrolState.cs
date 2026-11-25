
using System.Collections;
using StateMachine;
using UnityEngine;
using UnityEngine.AI;

public class EnemyPatrolState : MonoBehaviour, IEnemyState
{
    private Enemy enemy;

    public EnemyPatrolState(Enemy enemy)
    {
        this.enemy = enemy;
    }
    
    public void Enter()
    {
        enemy.GetRandomDestination();
    }

    public void Update()
    {
    }

    public void Exit()
    {
        throw new System.NotImplementedException();
    }
}