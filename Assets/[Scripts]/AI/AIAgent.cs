using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class AIAgent : MonoBehaviour
{
    protected NavMeshAgent agent;
    private System.Action onDestinationReached;

    private bool isMoving = false;
    private float stoppingThreshold = 0.1f;

    [SerializeField]
    private float rotationSpeed = 1000f;

    protected virtual void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
    }

    protected virtual void Update()
    {
        HandleRotation();
        CheckArrival();
    }

    void HandleRotation()
    {
        if (!isMoving || agent.pathPending || agent.velocity.sqrMagnitude < 0.01f)
            return;

        Vector3 moveDirection = agent.steeringTarget - transform.position;
        moveDirection.y = 0f;

        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection.normalized);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    void CheckArrival()
    {
        if (!isMoving || agent.pathPending)
            return;

        if (agent.remainingDistance <= agent.stoppingDistance + stoppingThreshold)
        {
            if (!agent.hasPath || agent.velocity.sqrMagnitude < 0.01f)
            {
                isMoving = false;
                onDestinationReached?.Invoke();
            }
        }
    }

    public void MoveTo(Vector3 destination, System.Action onReached = null)
    {
        bool pathSet = agent.SetDestination(destination);
        if (pathSet)
        {
            isMoving = true;
            onDestinationReached = onReached;
        }
        else
        {
            isMoving = false;
            onDestinationReached = null;
        }
    }

    public void StopMoving()
    {
        agent.ResetPath();
        isMoving = false;
        onDestinationReached = null;
    }
}