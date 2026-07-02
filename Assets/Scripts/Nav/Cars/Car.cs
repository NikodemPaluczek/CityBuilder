using UnityEngine;
using UnityEngine.AI;

public class Car : MonoBehaviour
{
    [SerializeField] private float carDetectionDistance = 3f;
    [SerializeField] private float rayHeight = 0.5f;
    [SerializeField] private float rayForwardOffset = 0.8f;
    [SerializeField] private LayerMask carLayer;

    private NavMeshAgent agent;
    private Rigidbody rb;

    private CarRoute route;
    private int currentPointIndex;

    private bool active;
    private bool stoppedByBlocker;
    private bool stoppedByCarAhead;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
    }

    public void Init(CarRoute newRoute)
    {
        route = newRoute;
        currentPointIndex = 1;

        active = true;
        agent.isStopped = false;

        SetNextPoint();
    }

    private void Update()
    {
        if (!active) return;
        if (agent == null) return;

        stoppedByCarAhead = IsCarAhead();
        UpdateStopState();

        if (IsStopped()) return;
        if (agent.pathPending) return;

        if (agent.remainingDistance <= 0.4f)
            SetNextPoint();
    }

    public void StopForBlocker()
    {
        stoppedByBlocker = true;
        UpdateStopState();
    }

    public void ResumeFromBlocker()
    {
        stoppedByBlocker = false;
        UpdateStopState();
    }

    private bool IsCarAhead()
    {
        Vector3 origin = transform.position;
        origin += Vector3.up * rayHeight;
        origin += transform.forward * rayForwardOffset;

        if (!Physics.Raycast(origin, transform.forward, out RaycastHit hit, carDetectionDistance, carLayer))
            return false;

        Car car = hit.collider.GetComponent<Car>();

        return car != null;
    }

    private void UpdateStopState()
    {
        bool shouldStop = IsStopped();

        agent.isStopped = shouldStop;

        if (shouldStop)
            ForceStop();
    }

    private bool IsStopped()
    {
        return stoppedByBlocker || stoppedByCarAhead;
    }

    private void ForceStop()
    {
        agent.velocity = Vector3.zero;

        if (rb == null) return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    private void SetNextPoint()
    {
        if (route == null)
        {
            Destroy(gameObject);
            return;
        }

        if (currentPointIndex >= route.Points.Length)
        {
            Destroy(gameObject);
            return;
        }

        Transform point = route.Points[currentPointIndex];

        if (point == null)
        {
            Destroy(gameObject);
            return;
        }

        agent.SetDestination(point.position);
        currentPointIndex++;
    }
    
}