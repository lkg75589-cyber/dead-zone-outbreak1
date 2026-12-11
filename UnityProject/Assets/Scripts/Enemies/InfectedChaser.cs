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
    [SerializeField] private float fallbackSpeed = 2.2f;
    [SerializeField] private float fallbackTurnSpeed = 240f;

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

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || target == null)
            return;

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;
        bool detected = distance <= detectionRange;

        if (agent.isOnNavMesh)
        {
            agent.isStopped = !detected;
            if (detected)
                agent.SetDestination(target.position);
        }
        else if (detected && distance > contactRange && offset.sqrMagnitude > 0.001f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(offset.normalized);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, desiredRotation, fallbackTurnSpeed * Time.deltaTime);

            Vector3 destination = new Vector3(
                target.position.x, transform.position.y, target.position.z);
            transform.position = Vector3.MoveTowards(
                transform.position, destination, fallbackSpeed * Time.deltaTime);
        }

        if (detected && distance <= contactRange && Time.time >= nextContactTime)
        {
            PlayerHealth health = target.GetComponent<PlayerHealth>();
            if (health != null)
                health.ApplyDamage(contactDamage);

            nextContactTime = Time.time + contactCooldown;
        }
    }
}
