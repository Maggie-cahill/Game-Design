using UnityEngine;
using UnityEngine.AI;

public class AiController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyViewpoint viewpoint;
    [SerializeField] private Transform player;
    [SerializeField] private NavMeshAgent agent;

    [Header("Movement")]
    [SerializeField] private float patrolSpeed = 2.0f;
    [SerializeField] private float chaseSpeed = 2.5f;
    [SerializeField] private float stoppingDistance = 0.25f;
    [SerializeField] private float loseSightDelay = 2.0f;
    [SerializeField] private float catchDistance = 1.5f;

    [SerializeField] private Transform[] route;

    public int CheckpointCount => route.Length;

    public Transform GetCheckpoint(int index)
    {
        if (route == null || index < 0 || index >= route.Length)
        {
            return null;
        }

        return route[index];
    }

    public float CatchDistance => catchDistance;

    private State currentState;
    private int checkpointIndex;

    public EnemyViewpoint Viewpoint
    {
        get
        {
            return viewpoint;
        }

    }

     public Transform Player
    {
        get
        {
            return player;
        }

    }

     public float PatrolSpeed
    {
        get
        {
            return patrolSpeed;
        }

    }

    public float ChaseSpeed
    {
        get
        {
            return chaseSpeed;
        }

    }

    public float LoseSightDelay
    {
        get
        {
            return loseSightDelay;
        }

    }

    public int CheckpointIndex
    {
        get
        {
            return checkpointIndex;
        }

    }

    private void Start()
    {
        bool referencesAreValid = ValidateReferences();

        if (referencesAreValid == false)
        {
            enabled = false;
            return;
        }

        agent.stoppingDistance = stoppingDistance;
        ChangeState(new Patrol(this));
    }

    private void Update()
    {
        currentState?.Tick();
    }

    public void ChangeState(State newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState.Enter();
    }

    private bool ValidateReferences()
    {
        if(viewpoint == null)
        {
            Debug.LogError("Viewpoint is not assigned.", this);
            return false;
        }

        if(player == null)
        {
            Debug.LogError("Player is not assigned.", this);
            return false;
        }

        if(agent == null)
        {
            Debug.LogError("agent is not assigned.", this);
            return false;
        }

        if(route == null || route.Length == 0)
        {
            Debug.LogError("Guard has no route", this);    
        }

        if (agent.isOnNavMesh == false)
        {
            Debug.LogError("The guard is not standing on a NavMesh. ", this);
            return false;
        }

        return true;
    }

    public void GoToNextCheckpoint()
    {
        if (route == null || route.Length == 0)
        {
            return;
        }

        checkpointIndex = (checkpointIndex + 1) % route.Length;
    }

    public void MoveTowards(Vector3 destination, float speed)
    {
        if (agent.isOnNavMesh == false)
        {
            return;
        }
        
        agent.speed = speed;
        agent.SetDestination(destination);
    }
    
    public bool HasReachedDestination()
    {
        if (agent.pathPending == true)
        {
            return false;
        }

        if (agent.remainingDistance > agent.stoppingDistance)
        {
            return false;
        }

        if (agent.hasPath == true)
        {
            if  (agent.velocity.sqrMagnitude > 0.01f)
            {
                return false;
            }
        }

        return true;
    }

}
