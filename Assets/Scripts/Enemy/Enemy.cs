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
    private NavMeshAgent navAgent;
    private Stack<IEnemyState> stateStack;

    void Start()
    {
        var agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
    }

    private void Awake()
    {
        stateStack = new Stack<IEnemyState>();
        stateStack.Push(new EnemyPatrolState(this));
    }

    private void Update()
    {
        currentState = stateStack.Peek().ToString();
        stateStack.Peek().Update();
    }

    public void NavigateTo(Vector2 destination)
    {
        IEnumerator Routine()
        {
            // The NavMeshAgent needs time to initialize. Wait for it to be ready before issuing a command.
            while (!navAgent.isOnNavMesh) yield return null;
            // Issue the navigate command.
            navAgent.SetDestination(destination);
        }

        StartCoroutine(Routine());
    }

    //https://www.reddit.com/r/Unity3D/comments/2vatyd/methods_of_returning_a_random_position_on_a/
    public void GetRandomDestination()
    {
        Vector2 direction = Random.insideUnitCircle * maxPatrolDistance;
        direction += (Vector2)transform.position;

        NavMeshHit hit;
        NavMesh.SamplePosition(direction, out hit, Random.Range(0f, maxPatrolDistance), 1);

        Vector3 destination = hit.position;

        navAgent.SetDestination(destination);
    }
}
