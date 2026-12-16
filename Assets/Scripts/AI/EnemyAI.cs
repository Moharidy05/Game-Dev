using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(EnemySensors))]
public class EnemyAI : MonoBehaviour
{
    public enum EnemyState
    {
        Patrol,
        Alert,
        Chase,
        Investigate,
        Stunned
    }

    private static List<EnemyAI> allEnemies = new List<EnemyAI>();

    [Header("Current State (Read Only)")]
    public EnemyState currentState = EnemyState.Patrol;

    [Header("Patrol Settings")]
    public Transform[] waypoints;
    public float patrolSpeed = 2.8f;
    public float waitTimeAtPoint = 1.5f;

    [Header("Reaction & Chase Settings")]
    public float reactionTime = 0.35f;
    public float chaseSpeed = 4.5f;
    public float investigateSpeed = 3.4f;
    public float investigateDuration = 3f;

    [Header("Stun & Communication Settings")]
    public float stunDuration = 3f;
    public float stunCooldown = 5f;
    private float nextAllowedStunTime = 0f;
    public float communicationRange = 12f;
    public float commReactionTime = 0.6f;

    [Header("Visual Feedback (Optional)")]
    public Renderer visorRenderer;

    private NavMeshAgent agent;
    private EnemySensors sensors;
    private Collider catchTrigger;
    private int currentWaypointIndex = 0;
    private float stateTimer = 0f;
    private bool hasCaughtPlayer = false;

    void OnEnable()
    {
        if (!allEnemies.Contains(this))
            allEnemies.Add(this);
    }

    void OnDisable()
    {
        allEnemies.Remove(this);
    }

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        sensors = GetComponent<EnemySensors>();

        catchTrigger = GetComponent<Collider>();
        ChangeState(EnemyState.Patrol);
    }

    void Update()
    {
        if (hasCaughtPlayer)
            return;

        switch (currentState)
        {
            case EnemyState.Patrol:
                UpdatePatrol();
                break;

            case EnemyState.Alert:
                UpdateAlert();
                break;

            case EnemyState.Chase:
                UpdateChase();
                break;

            case EnemyState.Investigate:
                UpdateInvestigate();
                break;

            case EnemyState.Stunned:
                UpdateStunned();
                break;
        }
    }

    public void ChangeState(EnemyState newState)
    {
        currentState = newState;
        stateTimer = 0f;
        agent.isStopped = false;

        if (catchTrigger != null)
            catchTrigger.enabled = (newState != EnemyState.Stunned);

        switch (newState)
        {
            case EnemyState.Patrol:
                agent.speed = patrolSpeed;
                SetVisorColor(Color.green);
                if (waypoints != null && waypoints.Length > 0)
                    if (waypoints[currentWaypointIndex] != null && agent.isOnNavMesh)
                        agent.SetDestination(waypoints[currentWaypointIndex].position);
                break;

            case EnemyState.Alert:
                agent.isStopped = true;
                SetVisorColor(Color.yellow);
                break;

            case EnemyState.Chase:
                agent.speed = chaseSpeed;
                SetVisorColor(Color.red);
                if (sensors != null)
                    AlertNearbyGuards(sensors.lastKnownPlayerPos);
                break;

            case EnemyState.Investigate:
                agent.speed = investigateSpeed;
                SetVisorColor(new Color(1f, 0.5f, 0f));
                if (sensors != null)
                    agent.SetDestination(sensors.lastKnownPlayerPos);
                break;

            case EnemyState.Stunned:
                agent.isStopped = true;
                SetVisorColor(Color.cyan);
                break;
        }
    }

    void UpdatePatrol()
    {
        if (sensors != null && sensors.canSeePlayer)
        {
            ChangeState(EnemyState.Alert);
            return;
        }

        if (waypoints == null || waypoints.Length == 0)
            return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            stateTimer += Time.deltaTime;
            if (stateTimer >= waitTimeAtPoint)
            {
                stateTimer = 0f;
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;

                if (waypoints[currentWaypointIndex] != null && agent.isOnNavMesh)
                    agent.SetDestination(waypoints[currentWaypointIndex].position);
            }
        }
    }

    void UpdateAlert()
    {
        LookToward(sensors.lastKnownPlayerPos);

        if (sensors.canSeePlayer)
        {
            stateTimer += Time.deltaTime;
            if (stateTimer >= reactionTime)
            {
                ChangeState(EnemyState.Chase);
            }
        }
        else
        {
            ChangeState(EnemyState.Investigate);
        }
    }

    void UpdateChase()
    {
        if (sensors.canSeePlayer && sensors.PlayerTransform != null)
        {
            agent.SetDestination(sensors.PlayerTransform.position);
        }
        else
        {
            ChangeState(EnemyState.Investigate);
        }
    }

    void UpdateInvestigate()
    {
        if (sensors.canSeePlayer)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            transform.Rotate(0f, 90f * Time.deltaTime, 0f);
            stateTimer += Time.deltaTime;

            if (stateTimer >= investigateDuration)
            {
                ChangeState(EnemyState.Patrol);
            }
        }
    }

    void UpdateStunned()
    {
        stateTimer += Time.deltaTime;
        if (stateTimer >= stunDuration)
        {
            ChangeState(EnemyState.Patrol);
        }
    }

    public void OnHeardNoise(Vector3 noisePos)
    {
        if (hasCaughtPlayer || currentState == EnemyState.Chase || currentState == EnemyState.Stunned)
            return;

        Debug.Log($"{name} heard player jump!");
        sensors.lastKnownPlayerPos = noisePos;
        ChangeState(EnemyState.Investigate);
    }

    public void OnFlared()
    {
        if (hasCaughtPlayer || Time.time < nextAllowedStunTime)
            return;

        nextAllowedStunTime = Time.time + stunDuration + stunCooldown;

        Debug.Log($"{name} stunned by Flare!");
        ChangeState(EnemyState.Stunned);
    }

    void AlertNearbyGuards(Vector3 targetPos)
    {
        foreach (EnemyAI other in allEnemies)
        {
            if (other == this || other == null)
                continue;

            float dist = Vector3.Distance(transform.position, other.transform.position);
            if (dist <= communicationRange)
            {
                other.ReceiveAllyAlert(targetPos);
            }
        }
    }

    public void ReceiveAllyAlert(Vector3 targetPos)
    {
        if (hasCaughtPlayer || currentState != EnemyState.Patrol)
            return;

        StartCoroutine(DelayedAllyInvestigate(targetPos));
    }

    IEnumerator DelayedAllyInvestigate(Vector3 targetPos)
    {
        yield return new WaitForSeconds(commReactionTime);

        if (!hasCaughtPlayer && currentState == EnemyState.Patrol)
        {
            Debug.Log($"{name} received alert from nearby guard!");
            sensors.lastKnownPlayerPos = targetPos;
            ChangeState(EnemyState.Investigate);
        }
    }

    void LookToward(Vector3 targetPos)
    {
        Vector3 dir = targetPos - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 8f * Time.deltaTime);
        }
    }

    void SetVisorColor(Color color)
    {
        if (visorRenderer != null)
        {
            visorRenderer.material.color = color;
        }
    }

    void OnTriggerEnter(Collider other)
    {
                if (hasCaughtPlayer || currentState == EnemyState.Stunned)
            return;

        if (other.CompareTag("Player"))
        {
            hasCaughtPlayer = true;
            agent.isStopped = true;
            Debug.Log("CAUGHT PLAYER! Enemy touched the player.");
        }
    }
}