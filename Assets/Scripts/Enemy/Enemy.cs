using System;
using System.Collections;
using System.Collections.Generic;
using StateMachine;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;
public class Enemy : MonoBehaviour, IHurtable
{
    //Behaviour
    [SerializeField] private string currentState;
    [SerializeField] private float maxPatrolDistance;
    [SerializeField] private float detectionDistance;
    [SerializeField] public float patrolWaitTime;
    [SerializeField] public float giveUpTime;
    [SerializeField] public float randomShootMaxTime;
    [Header("Speeds")]
    [SerializeField] private float initialSpeed;
    [SerializeField] private float initialAccel;
    [SerializeField] private float chaseSpeed;
    [SerializeField] private float chaseAccel;
    [SerializeField] private float turnSpeed;
    [Header("Bullets")]
    [SerializeField] private float bulletSpeed;
    [SerializeField] private float aimSpread = 8f; 

    private NavMeshAgent _navAgent;
    private Stack<IEnemyState> _stateStack;
    private GameObject _player;
    private Rigidbody2D _playerRigidBody2D;
    private GameObject _projectileSpawnPoint;

    private void Awake()
    {
        _navAgent = GetComponent<NavMeshAgent>();
        _navAgent.updateRotation = false;
        _navAgent.updateUpAxis = false;
        _navAgent.speed = initialSpeed;
        _navAgent.acceleration = initialAccel;

        _stateStack = new Stack<IEnemyState>();
        _stateStack.Push(new EnemyPatrolState(this));
        _stateStack.Peek().Enter();
        _player = GameObject.Find("Player");
        _playerRigidBody2D = _player.GetComponent<Rigidbody2D>();
        _projectileSpawnPoint = transform.Find("EnemyProjectileSpawnPoint").gameObject;
        Finder.GameController.Enemies.Add(this);
    }

    private void Update()
    {
        currentState = _stateStack.Peek().ToString();
        _stateStack.Peek().Update();
        FaceMovementDirection();
    }

    public void SetNavAgentChaseSpeed()
    {
        _navAgent.speed = chaseSpeed;
        _navAgent.acceleration = chaseAccel;
    }

    public void SetNavAgentPatrolSpeed()
    {
        _navAgent.speed = initialSpeed;
        _navAgent.acceleration = initialAccel;
    }

    public void Shoot()
    {
        //Spread aidé avec Claude.ai
        float error = Random.Range(-aimSpread, aimSpread);
        Quaternion rot = _projectileSpawnPoint.transform.rotation * Quaternion.Euler(0f, 0f, error);
        ObjectPools.Bullet.Place(_projectileSpawnPoint.transform.position, rot);
    }

    private void FaceMovementDirection()
    {
        //Aidé par Claude.ai
        Vector2 vel = _navAgent.velocity;
        if (vel.sqrMagnitude < 0.01f) return;

        float angle = Mathf.Atan2(vel.y, vel.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    //https://discussions.unity.com/t/2d-ai-how-to-get-the-ai-to-aim-ahead-of-its-target/137441/2
    //Vitesse de rotation (RotateTowards) avec Claude.ai
    public void FacePlayer()
    {
        Vector2 targetPos = _player.transform.position;
        Vector2 targetVel = _playerRigidBody2D.linearVelocity / 10;

        float distance = ((Vector3)targetPos - transform.position).magnitude;
        Vector3 leadPos = targetPos + (distance / bulletSpeed) * targetVel;

        Vector2 direction = leadPos - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle);
        float realTurnSpeed = turnSpeed * 100;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, realTurnSpeed * Time.deltaTime);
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
            _navAgent.SetDestination(destination);
        }
    }
    //https://medium.com/@youngchae.depriest/detecting-objects-using-2d-raycasting-in-unity-40cfa9c79234
    public bool DetectPlayer()
    {
        Vector2 playerPosition = _player.transform.localPosition;
        float distance = Vector2.Distance(transform.position, playerPosition);
        Vector2 direction = playerPosition - (Vector2)transform.position;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, detectionDistance,
            LayerMask.GetMask("Player", "Wall"));

        if (hit.collider != null && hit.collider.CompareTag("Player"))
        {
            Debug.DrawRay(transform.position, direction, Color.red);
            return true;
        }
        return false;
    }

    public Vector3 GetPlayerLocation()
    {
        return _player.transform.position;
    }

    public void PushState(IEnemyState state)
    {
        _stateStack.Peek().Exit();
        _stateStack.Push(state);
        _stateStack.Peek().Enter();
    }

    public void PopState()
    {
        _stateStack.Peek().Exit();
        _stateStack.Pop();
        _stateStack.Peek().Enter();
    }

    public void ClearNavAgentDestination()
    {
        _navAgent.SetDestination(transform.position);
    }

    public void SetNavAgentDestination(Vector3 destination)
    {
        _navAgent.SetDestination(destination);
    }

    public void Hurt()
    {
        Finder.GameController.Enemies.Remove(this);
        ObjectPools.BloodImpactFX.Place(transform.position, transform.rotation);
        gameObject.SetActive(false);
    }
}
