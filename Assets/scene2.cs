using UnityEngine;
using UnityEngine.AI;

public class villan : MonoBehaviour
{
    public Transform hero;       // Reference to Hero (can assign in Inspector or auto-find)
    public float chaseRange = 10f;
    public float attackRange = 2f;
    public int damage = 10;

    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // Auto-find Hero if not assigned in Inspector
        if (hero == null)
        {
            GameObject heroObj = GameObject.FindGameObjectWithTag("Player");
            if (heroObj != null)
                hero = heroObj.transform;
        }
    }

    void Update()
    {
        if (hero == null) return; // safety check

        float distance = Vector3.Distance(transform.position, hero.position);

        if (distance <= chaseRange && distance > attackRange)
        {
            // Chase hero
            agent.isStopped = false;
            agent.SetDestination(hero.position);
        }
        else if (distance <= attackRange)
        {
            // Attack hero
            agent.isStopped = true;
            AttackHero();
        }
        else
        {
            // Idle
            agent.isStopped = true;
        }
    }

    void AttackHero()
    {
        Debug.Log("Zombie attacks the hero!");
        // Later: Reduce hero health here
    }
}
