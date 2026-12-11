using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class InfectedChaser : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float detectionRange = 12f;
    [SerializeField] private float contactRange = 1.6f;
    [SerializeField] private float contactCooldown = 1.5f;
    [SerializeField] private int contactDamage = 8;

    private NavMeshAgent agent;
    private float nextContactTime;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        if (target == null)
        {
            PlayerHealth player = FindFirstObjectByType<PlayerHealth>();
            if (player != null)
                target = player.transform;
        }
    }

    private void Update()
    {
        if (target == null || !agent.isOnNavMesh)
            return;

        float distance = Vector3.Distance(transform.position, target.position);
        bool detected = distance <= detectionRange;

        agent.isStopped = !detected;
        if (!detected)
            return;

        agent.SetDestination(target.position);

        if (distance <= contactRange && Time.time >= nextContactTime)
        {
            PlayerHealth health = target.GetComponent<PlayerHealth>();
            if (health != null)
                health.ApplyDamage(contactDamage);

            nextContactTime = Time.time + contactCooldown;
        }
    }
}
