
using UnityEngine;
using UnityEngine.AI;

public class NPCController : MonoBehaviour
{
    public enum NPCState
    {
        Idle,
        Walking,
        Talking
    }

    [Header("NPC Settings")]
    [SerializeField] private float walkRadius = 15f;
    [SerializeField] private float waitTime = 3f;
    [SerializeField] private float lookSpeed = 4f;

    private NavMeshAgent agent;
    private NPCState currentState;
    private float waitTimer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        if (agent == null)
            Debug.LogError("NPC needs a NavMeshAgent!");
    }

    private void Start()
    {
        SetIdle();
    }

    private void Update()
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        switch (currentState)
        {
            case NPCState.Idle:
                HandleIdle();
                break;

            case NPCState.Walking:
                HandleWalking();
                break;
        }
    }

    private void HandleIdle()
    {
        waitTimer -= Time.deltaTime;

        if (waitTimer <= 0f)
            ChooseDestination();
    }

    private void HandleWalking()
    {
        if (!agent.pathPending &&
            agent.remainingDistance <= agent.stoppingDistance)
        {
            SetIdle();
        }
    }

    private void ChooseDestination()
    {
        Vector3 randomDirection =
            Random.insideUnitSphere * walkRadius;

        randomDirection += transform.position;

        if (NavMesh.SamplePosition(
            randomDirection,
            out NavMeshHit hit,
            walkRadius,
            NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
            currentState = NPCState.Walking;
        }
        else
        {
            SetIdle();
        }
    }

    private void SetIdle()
    {
        currentState = NPCState.Idle;
        waitTimer = waitTime;

        if (agent != null)
            agent.ResetPath();
    }

    public void StartConversation()
    {
        currentState = NPCState.Talking;

        if (agent != null)
            agent.isStopped = true;
    }

    public void EndConversation()
    {
        if (agent != null)
            agent.isStopped = false;

        SetIdle();
    }
}
