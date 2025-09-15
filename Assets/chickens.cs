using UnityEngine;
using UnityEngine.AI;

public class ChickenAI_IfElse : MonoBehaviour
{
    public Transform home;
    public float wanderRadius = 5f;
    public float detectionRange = 6f;
    private NavMeshAgent agent;
    private GameObject dog;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        dog = GameObject.FindWithTag("Player");
        Wander();
    }

    void Update()
    {
        float distanceToDog = Vector3.Distance(transform.position, dog.transform.position);

        if (distanceToDog < detectionRange)   // Dog is near
        {
            // Run away from dog
            Vector3 fleeDir = (transform.position - dog.transform.position).normalized;
            Vector3 fleePos = transform.position + fleeDir * wanderRadius;
            agent.SetDestination(fleePos);
        }
        else if (Vector3.Distance(transform.position, home.position) > 2f)
        {
            // Move towards home
            agent.SetDestination(home.position);
        }
        else
        {
            // Idle wander
            if (!agent.hasPath)
                Wander();
        }
    }

    void Wander()
    {
        Vector3 randomPoint = Random.insideUnitSphere * wanderRadius + transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomPoint, out hit, wanderRadius, 1))
            agent.SetDestination(hit.position);
    }
}
