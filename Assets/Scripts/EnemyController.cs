using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
   public enum States
   {
        Patrolling,
        Chasing,
        Searching,
        Attacking,
   }

public States currentState;

private NavMeshAgent _agent;

private Transform _playerTransform;

[SerializeField] private Transform[] _patrolPoints;
[SerializeField] private int _patrolIndex;

[SerializeField] private Transform _patrolAreaCenter;
[SerializeField] private Vector2 _patrolAreaSize;

[SerializeField] private float _detectionRange = 2;

private float _searchTimer;
[SerializeField] private float _searchWaitTime = 10;
[SerializeField] private float _searchRadius = 4;
private Vector3 _playerLastPositionKnown;



    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();

        //_playerTransform = GameObject.FindGameObjectsWithTag("Player").transform;
    }

    void Start()
    {
        currentState = States.Patrolling;

        SetRandomPatrolPoint();
    }

    
    void Update()
    {
        switch (currentState)
        {
            case States.Patrolling:
                Patrol();
                break;
            case States.Chasing:
                Chase();
                break;
            case States.Searching:
                Search();
                break;
            case States.Attacking:
                Attack();
                break;
        }
    }


    void Patrol()
    {
        if(PlayerOnRange())
        {
            currentState = States.Searching;
        }
        if(_agent.remainingDistance < 0.5f)
        {   
            //SetRandomPatrolPoint();
            SetRandomAreaPoint();
        }
    }
    
    void Chase()
    {
        if(PlayerOnRange())
        {
          currentState = States.Patrolling;
        }
        _agent.SetDestination(_playerTransform.position);
    }

    void Search()
    {
        _searchTimer += Time.deltaTime;

        if(_searchTimer < _searchWaitTime)
        {
            if(_agent.remainingDistance < 0.5f)
            { 
                SetRandomSearchPoint(_playerLastPositionKnown, _searchRadius);
            }
        }
    }

    void Attack()
    {

    }

    void SetRandomSearchPoint(Vector3 center, float radius)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere + radius;

        NavMeshHit hit;
        if(NavMesh.SamplePosition(randomPoint, out hit, 4, NavMesh.AllAreas))
        {
            _agent.SetDestination(hit.position);
        }
        else
        {
            currentState = States.Patrolling;
        }
    }

    bool PlayerOnRange()
    {
        return Vector3.Distance(transform.position, _playerTransform.position) < _detectionRange;
    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0,_patrolPoints.Length);
        _agent.SetDestination(_patrolPoints[_patrolIndex].position);
    }

    void SetRandomAreaPoint()
    {
        float RandomX = Random.Range(-_patrolAreaSize.x / 2, _patrolAreaSize.x /2);
        float RandomY = Random.Range(-_patrolAreaSize.y / 2, _patrolAreaSize.y /2);

        Vector3 RandomPoint = new Vector3(_patrolAreaCenter.position.x + RandomX, _patrolAreaCenter.position.y, _patrolAreaCenter.position.z + RandomY);

        _agent.SetDestination(RandomPoint);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(_patrolAreaCenter.position, new Vector3(_patrolAreaSize.x, 2, _patrolAreaSize.y));

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
    }
}
