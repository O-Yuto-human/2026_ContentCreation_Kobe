using UnityEngine;
using UnityEngine.AI;

public class NavMeshRoute : MonoBehaviour
{
    [SerializeField] public Transform[] checkPoints;

    public float speed = 2.0f;

    private int currentPoint = 0;

    private NavMeshAgent agent;

    private void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        agent.speed = speed;
        agent.stoppingDistance = 0.2f;
        agent.autoBraking = false;

        agent.SetDestination(checkPoints[currentPoint].position);
    }

    public void ParentMove()
    {
        if (!agent.pathPending &&
            agent.remainingDistance <= 0.2f)
        {
            currentPoint++;

            if (currentPoint >= checkPoints.Length)
                currentPoint = 0;

            agent.SetDestination(checkPoints[currentPoint].position);
        }
    }
}