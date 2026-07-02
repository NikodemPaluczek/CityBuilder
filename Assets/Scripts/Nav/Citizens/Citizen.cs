using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class Citizen : MonoBehaviour
{
    private NavMeshAgent agent;
    private CitizensManager manager;

    private bool active;

    private Animator _animator;

    public bool IsInBuilding;

    private bool canEnterCafe = true;
    private Coroutine cafeCooldownCoroutine;

    public bool CanEnterCafe => canEnterCafe;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        manager = FindFirstObjectByType<CitizensManager>();
        _animator = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        if (manager != null)
            manager.OnAgentReachedTarget(this);
    }

    public void SetTarget(Vector3 position)
    {
        if (agent == null) return;
        if (!agent.enabled) return;
        if (IsInBuilding) return;

        active = true;
        agent.isStopped = false;
        agent.SetDestination(position);
    }

    private void ManageAnimation()
    {
        if (_animator == null) return;
        if (agent == null) return;
        if (!agent.enabled) return;

        Vector3 localVelocity = transform.InverseTransformDirection(agent.velocity);
        float normalizedX = agent.speed > 0 ? localVelocity.x / agent.speed : 0f;
        float normalizedZ = agent.speed > 0 ? localVelocity.z / agent.speed : 0f;

        _animator.SetFloat("VelocityX", normalizedX);
        _animator.SetFloat("VelocityZ", normalizedZ);
    }

    private void Update()
    {
        if (IsInBuilding)
            return;

        ManageAnimation();

        if (!active || agent == null || manager == null) return;
        if (!agent.enabled) return;

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            active = false;
            agent.isStopped = true;

            manager.OnAgentReachedTarget(this);
        }
    }

    public void EnterBuilding(Vector3 insidePosition)
    {
        IsInBuilding = true;
        active = false;

        if (agent != null && agent.enabled)
        {
            agent.isStopped = true;
            agent.ResetPath();
            agent.enabled = false;
        }

        transform.position = insidePosition;

        if (_animator != null)
        {
            _animator.SetFloat("VelocityX", 0f);
            _animator.SetFloat("VelocityZ", 0f);
        }
    }

    public void ExitBuilding(Vector3 exitPosition, float reenterCooldown)
    {
        Vector3 finalPosition = exitPosition;

        if (NavMesh.SamplePosition(exitPosition, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            finalPosition = hit.position;

        transform.position = finalPosition;

        if (agent != null)
        {
            agent.enabled = true;

            if (agent.isOnNavMesh)
                agent.Warp(finalPosition);

            agent.isStopped = false;
        }

        IsInBuilding = false;

        StartCafeCooldown(reenterCooldown);

        if (manager != null)
            manager.AssignNewTarget(this);
    }

    public void StartCafeCooldown(float duration)
    {
        if (cafeCooldownCoroutine != null)
            StopCoroutine(cafeCooldownCoroutine);

        cafeCooldownCoroutine = StartCoroutine(CafeCooldown(duration));
    }

    private IEnumerator CafeCooldown(float duration)
    {
        canEnterCafe = false;

        yield return new WaitForSeconds(duration);

        canEnterCafe = true;
        cafeCooldownCoroutine = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (IsInBuilding) return;
        if (!canEnterCafe) return;

        if (other.CompareTag("EntranceCollider"))
        {
            Cafe cafe = other.GetComponentInParent<Cafe>();
            cafe?.ManageCustomer(this);
        }
    }
}