using UnityEngine;
using UnityEngine.AI;

public class ChickenAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public Transform home;
    public Transform dog;

    private float wanderRadius = 10f;
    private float dogDetectRange = 5f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        Wander();
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, dog.position);

        if (distance < dogDetectRange)
        {
        
            Vector3 dirToDog = transform.position - dog.position;
            Vector3 fleePos = transform.position + dirToDog.normalized * 5f;
            agent.SetDestination(fleePos);
        }
        else if (Vector3.Distance(transform.position, home.position) > 2f)
        {
            
            if (!agent.hasPath || agent.remainingDistance < 0.5f)
                Wander();
        }
        else
        {
           
            agent.ResetPath();
        }
    }

    void Wander()
    {
        Vector3 randomPos = Random.insideUnitSphere * wanderRadius + transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPos, out hit, wanderRadius, 1))
        {
            agent.SetDestination(hit.position);
        }
    }
}
