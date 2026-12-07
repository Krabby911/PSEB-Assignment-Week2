using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform target;
    public float updateRate = 0.2f;

    NavMeshAgent agent;
    Animator animator;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

        if (target == null)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) target = p.transform;
        }
        InvokeRepeating(nameof(UpdateDestination), 0f, updateRate);
    }

    void UpdateDestination()
    {
        if (target != null && agent.isOnNavMesh)
            agent.SetDestination(target.position);
    }

    void Update()
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", agent.velocity.magnitude);
            animator.SetFloat("MotionSpeed", 1f);
        }
    }
}