using System;
using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;
public class Enemy : MonoBehaviour
{
    //Behaviour
    [SerializeField] private string currentState;
    [SerializeField] private float maxPatrolDistance;
    [SerializeField] private float speed;
    [SerializeField] private float accel;
    [SerializeField] public float patrolWaitTime;
    
    private NavMeshAgent navAgent;
    private Stack<IEnemyState> stateStack;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        navAgent.updateRotation = false;
        navAgent.updateUpAxis = false;
        navAgent.speed = speed;
        navAgent.acceleration = accel;
        
        stateStack = new Stack<IEnemyState>();
        stateStack.Push(new EnemyPatrolState(this));
        stateStack.Peek().Enter();
    }

    private void Update()
    {
        currentState = stateStack.Peek().ToString();
        stateStack.Peek().Update();
    }

    //https://www.reddit.com/r/Unity3D/comments/2vatyd/methods_of_returning_a_random_position_on_a/
    public void GetRandomDestination()
    {
        Vector2 direction = Random.insideUnitCircle * maxPatrolDistance;
        direction += (Vector2)transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(direction, out hit, Random.Range(0f, maxPatrolDistance), 1))
        {
            Vector3 destination = hit.position;
            Debug.Log("Patrolling destination");
            navAgent.SetDestination(destination);
        }
        else
        {
            Debug.Log("Patrol destination incorrect, staying put...");
        }
    }
}
