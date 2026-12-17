using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private Transform player;
    [SerializeField] private float walkSpeedThreshold = 0.1f;
    [SerializeField] private float chaseSpeedThreshold = 3.2f;
    [SerializeField] private float attackDistance = 2.0f;
    [SerializeField] private float attackCooldown = 1.5f;

    private Vector3 lastPosition;
    private float attackTimer;

    void Start()
    {
        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject p = GameObject.Find("TEMP_PlayerRef");
            if (p != null) player = p.transform;
        }

        lastPosition = transform.position;
    }

    void Update()
    {
        if (animator == null) return;

        float speed = Vector3.Distance(transform.position, lastPosition) / Mathf.Max(Time.deltaTime, 0.0001f);
        lastPosition = transform.position;

        bool isMoving = speed > walkSpeedThreshold;
        bool isChasing = speed > chaseSpeedThreshold;

        animator.SetBool("isMoving", isMoving);
        animator.SetBool("isChasing", isChasing);

        if (attackTimer > 0f)
            attackTimer -= Time.deltaTime;

        if (player != null && attackTimer <= 0f)
        {
            float dist = Vector3.Distance(transform.position, player.position);
            if (dist <= attackDistance)
            {
                animator.SetTrigger("Attack");
                attackTimer = attackCooldown;
            }
        }
    }
}