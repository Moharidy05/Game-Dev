using UnityEngine;

public class EnemySensors : MonoBehaviour
{
    [Header("Vision Settings")]
    public float viewDistance = 12f;
    [Range(0f, 180f)]
    public float viewAngle = 90f;
    public float eyeHeight = 0.3f;
    public float senseInterval = 0.1f;

    [Header("Hearing & Flare Settings")]
    public float hearingRange = 8f;
    public float flareStunRange = 10f;

    [Header("Live Status (Read Only)")]
    public bool canSeePlayer = false;
    public Vector3 lastKnownPlayerPos;

    private Transform playerTransform;
    private PlayerController playerController;
    private PlayerCollisionHandler playerCollision;
    private EnemyAI enemyAI;
    private float senseTimer = 0f;

    public Transform PlayerTransform => playerTransform;

    void Start()
    {
        enemyAI = GetComponent<EnemyAI>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerController = playerObj.GetComponent<PlayerController>();
            playerCollision = playerObj.GetComponent<PlayerCollisionHandler>();

            if (playerController != null)
            {
                playerController.OnJumpExecuted += HandlePlayerJump;
                playerController.OnFlarePressed += HandlePlayerFlare;
            }
        }
    }

    void OnDestroy()
    {
        if (playerController != null)
        {
            playerController.OnJumpExecuted -= HandlePlayerJump;
            playerController.OnFlarePressed -= HandlePlayerFlare;
        }
    }

    void Update()
    {
        senseTimer += Time.deltaTime;
        if (senseTimer >= senseInterval)
        {
            senseTimer = 0f;
            canSeePlayer = CheckVision();

            if (canSeePlayer && playerTransform != null)
            {
                lastKnownPlayerPos = playerTransform.position;
            }
        }
    }

    bool CheckVision()
    {
        if (playerTransform == null)
            return false;

        if (playerCollision != null && playerCollision.IsInShadowZone)
            return false;

        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
        Vector3 toPlayer = playerTransform.position - eyePos;
        float distance = toPlayer.magnitude;

        float visibility = (playerController != null) ? playerController.VisibilityMultiplier : 1f;
        float effectiveDistance = viewDistance * visibility;

        if (distance > effectiveDistance || distance <= 0.001f)
            return false;

        Vector3 dirToPlayer = toPlayer / distance;
        float dot = Vector3.Dot(transform.forward, dirToPlayer);
        float minDot = Mathf.Cos((viewAngle * 0.5f) * Mathf.Deg2Rad);

        if (dot < minDot)
            return false;

        if (Physics.Raycast(eyePos, dirToPlayer, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == playerTransform || hit.transform.IsChildOf(playerTransform))
            {
                return true;
            }
        }

        return false;
    }

    void HandlePlayerJump()
    {
        if (!isActiveAndEnabled || playerTransform == null || enemyAI == null)
            return;

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        if (distance <= hearingRange)
        {
            lastKnownPlayerPos = playerTransform.position;
            enemyAI.OnHeardNoise(playerTransform.position);
        }
    }

    void HandlePlayerFlare()
    {
        if (!isActiveAndEnabled || playerTransform == null || enemyAI == null)
            return;

        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
        Vector3 toPlayer = playerTransform.position - eyePos;
        float distance = toPlayer.magnitude;

        if (distance > flareStunRange)
            return;

      
        if (distance <= 1.2f)
        {
            enemyAI.OnFlared();
            return;
        }

        if (Physics.Raycast(eyePos, toPlayer / distance, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
        {
            if (hit.transform == playerTransform || hit.transform.IsChildOf(playerTransform))
            {
                enemyAI.OnFlared();
            }
        }
    }

    void OnDrawGizmos()
    {
        Vector3 eyePos = transform.position + Vector3.up * eyeHeight;
        float visibility = (Application.isPlaying && playerController != null) ? playerController.VisibilityMultiplier : 1f;
        float effectiveDistance = viewDistance * visibility;

        Vector3 leftDir = Quaternion.Euler(0f, -viewAngle * 0.5f, 0f) * transform.forward;
        Vector3 rightDir = Quaternion.Euler(0f, viewAngle * 0.5f, 0f) * transform.forward;

        Gizmos.color = canSeePlayer ? Color.red : Color.yellow;
        Gizmos.DrawRay(eyePos, leftDir * effectiveDistance);
        Gizmos.DrawRay(eyePos, rightDir * effectiveDistance);
        Gizmos.DrawLine(eyePos + leftDir * effectiveDistance, eyePos + rightDir * effectiveDistance);

        if (canSeePlayer && playerTransform != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(eyePos, playerTransform.position);
        }
    }

    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(0f, 0.7f, 1f, 0.5f);
        Gizmos.DrawWireSphere(transform.position, hearingRange);
    }
}