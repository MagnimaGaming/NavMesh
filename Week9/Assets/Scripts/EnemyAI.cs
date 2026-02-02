using UnityEngine;
using UnityEngine.AI;

public enum EnemyState
{
    Patrol,
    Chase
}

public class EnemyAI : MonoBehaviour
{
    // LINE OF SIGHT 
    public float viewAngle = 60f;
    public float viewDistance = 10f;
    public LayerMask obstacleMask;
    public LayerMask playerMask;

    public EnemyState currentState;
    public Transform player;
    public float chaseDistance = 10f;

    private NavMeshAgent agent;
    private EnemyPatrol patrol;

    // up to certain distance
    public float maxChaseDistance = 15f;
    private Vector3 startChasePos;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        patrol = GetComponent<EnemyPatrol>();
        currentState = EnemyState.Patrol;
    }

    void Update()
    {
        switch (currentState)
        {
            case EnemyState.Patrol:
                PatrolState();
                break;

            case EnemyState.Chase:
                ChaseState();
                break;
        }
    }

    void PatrolState()
    {
        patrol.enabled = true;

        if (CanSeePlayer())
        {
            startChasePos = transform.position;
            currentState = EnemyState.Chase;
        }
    }

    void ChaseState()
    {
        patrol.enabled = false;
        agent.SetDestination(player.position);

        float chasedDistance = Vector3.Distance(startChasePos, transform.position);

        if (chasedDistance >= maxChaseDistance)
        {
            currentState = EnemyState.Patrol;
        }

        if (!CanSeePlayer())
        {
            currentState = EnemyState.Patrol;
        }
    }

    bool CanSeePlayer()
    {
        Vector3 dirToPlayer = (player.position - transform.position).normalized;

        if (Vector3.Angle(transform.forward, dirToPlayer) < viewAngle / 2)
        {
            float distance = Vector3.Distance(transform.position, player.position);

            if (!Physics.Raycast(transform.position, dirToPlayer, distance, obstacleMask))
            {
                return true;
            }
        }
        return false;
    }
}
