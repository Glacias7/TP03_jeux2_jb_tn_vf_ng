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
    [SerializeField] public float patrolWaitTime;
    [SerializeField] private float initialSpeed;
    [SerializeField] private float initialAccel;
    
    private NavMeshAgent navAgent;
    private Stack<IEnemyState> stateStack;

    private void Awake()
    {
        navAgent = GetComponent<NavMeshAgent>();
        navAgent.updateRotation = false;
        navAgent.updateUpAxis = false;
        navAgent.speed = initialSpeed;
        navAgent.acceleration = initialAccel;
        
        stateStack = new Stack<IEnemyState>();
        stateStack.Push(new EnemyPatrolState(this));
        stateStack.Peek().Enter();
    }

    private void Update()
    {
        currentState = stateStack.Peek().ToString();
        stateStack.Peek().Update();
        FaceMovementDirection();
    }

    public void SetNavAgentChaseSpeed()
    {
        navAgent.speed = 4;
        navAgent.acceleration = 5;
    }

    private void FaceMovementDirection()
    {
        //Aidé par Claude.ai
        Vector2 vel = navAgent.velocity;
        if (vel.sqrMagnitude < 0.01f) return;

        float angle = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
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
            navAgent.SetDestination(destination);
        }
    }

    public void detectPlayer()
    {
        Vector2 playerPosition = GameObject.Find("Player").transform.localPosition;
        Vector2 direction = playerPosition - (Vector2)transform.position;
        Debug.DrawRay(transform.position, direction, Color.red);
    }

    public void ClearNavAgentPath()
    {
        navAgent.ResetPath();
    }
}
