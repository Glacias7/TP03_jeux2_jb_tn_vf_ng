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
    [SerializeField] public float giveUpTime;
    [SerializeField] private float detectionDistance;
    [Header("Speeds")]
    [SerializeField] private float initialSpeed;
    [SerializeField] private float initialAccel;
    [SerializeField] private float ChaseSpeed;
    [SerializeField] private float ChaseAccel;
    [Header("Bullets")]
    [SerializeField] private float bulletSpeed;
    
    private NavMeshAgent navAgent;
    private Stack<IEnemyState> stateStack;
    private GameObject player;
    private Rigidbody2D playerRigidBody2D;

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
        player = GameObject.Find("Player");
        playerRigidBody2D = player.GetComponent<Rigidbody2D>();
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

    public void SetNavAgentPatrolSpeed()
    {
        navAgent.speed = initialSpeed;
        navAgent.acceleration = initialAccel;
    }

    private void FaceMovementDirection()
    {
        //Aidé par Claude.ai
        Vector2 vel = navAgent.velocity;
        if (vel.sqrMagnitude < 0.01f) return;

        float angle = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
    
    //https://discussions.unity.com/t/2d-ai-how-to-get-the-ai-to-aim-ahead-of-its-target/137441/2
    //Vitesse de rotation avec Claude.ai
    public void FacePlayer()
    {
        Vector2 targetPos = player.transform.position;
        Vector2 targetVel = playerRigidBody2D.linearVelocity / 10;
          
        float distance = ((Vector3)targetPos-transform.position).magnitude;
        Vector3 leadPos = targetPos + (distance/bulletSpeed)*targetVel;

        Vector2 direction = leadPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, 2f);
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
    //https://medium.com/@youngchae.depriest/detecting-objects-using-2d-raycasting-in-unity-40cfa9c79234
    public bool detectPlayer()
    {
        Vector2 playerPosition = player.transform.localPosition;
        float distance = Vector2.Distance(transform.position, playerPosition);
        Vector2 direction = playerPosition - (Vector2)transform.position;
        
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, detectionDistance, LayerMask.GetMask("Player", "Wall"));

        if (hit.collider.CompareTag("Player"))
        {
            Debug.DrawRay(transform.position, direction, Color.red);
            return true;
        }
        return false;
    }

    public Vector3 getPlayerLocation()
    {
        return player.transform.localPosition;
    }
    
    public void PushState(IEnemyState state)
    {
        stateStack.Peek().Exit();
        stateStack.Push(state);
        stateStack.Peek().Enter();
    }
    
    public void PopState()
    {
        stateStack.Peek().Exit();
        stateStack.Pop();
        stateStack.Peek().Enter();
    }

    public void ClearNavAgentDestination()
    {
        navAgent.SetDestination(transform.position);
    }

    public void SetNavAgentDestination(Vector3 destination)
    {
        navAgent.SetDestination(destination);
    }
}
