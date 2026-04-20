using UnityEngine;

public class EnemyController_Flee : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private LineOfSight los;
    [SerializeField] private FSM2 fsm;

    [Header("Movement")]
    [SerializeField] private float speed = 4f;
    [SerializeField] private float fleeSpeedMultiplier = 1.5f;
    [SerializeField] private float patrolRadius = 5f;

    Rigidbody rb;

    Vector3 patrolTarget;
    float stateTimer;

    Vector3 lastPosition;
    float stuckTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (los == null)
            los = GetComponent<LineOfSight>();

        if (fsm == null)
            fsm = GetComponent<FSM2>();
    }

    void Start()
    {
        SetNewPatrolPoint();
        lastPosition = transform.position;
    }

    void Update()
    {
        bool canSeePlayer =
            los.isInRange(transform, player) &&
            los.isInAngle(transform, player) &&
            los.hasLineOfSight(transform, player);

        fsm.UpdateState(canSeePlayer);

        ExecuteState();

        CheckIfStuck();
    }

    void ExecuteState()
    {
        switch (fsm.currentState)
        {
            case FSM2.EnemyState.Patrol:
                Patrol();
                break;

            case FSM2.EnemyState.Idle:
                Idle();
                break;

            case FSM2.EnemyState.Flee:
                Flee();
                break;
        }
    }

    void Patrol()
    {
        MoveTo(patrolTarget, speed);

        if (Vector3.Distance(transform.position, patrolTarget) < 0.5f)
        {
            rb.linearVelocity = Vector3.zero;
            stateTimer = 4f;
            fsm.SetState(FSM2.EnemyState.Idle);
        }

        if (stuckTimer > 1.5f)
        {
            rb.linearVelocity = Vector3.zero;
            SetNewPatrolPoint();
            stuckTimer = 0f;
        }
    }

    void Idle()
    {
        rb.linearVelocity = Vector3.zero;

        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            SetNewPatrolPoint();
            fsm.SetState(FSM2.EnemyState.Patrol);
        }
    }

    void Flee()
    {
        Vector3 dir = transform.position - player.position;
        dir.y = 0;

        if (dir.sqrMagnitude < 0.01f)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 moveDir = dir.normalized;

        rb.linearVelocity = moveDir * speed * fleeSpeedMultiplier;

        transform.forward = moveDir;

        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            SetNewPatrolPoint();
            fsm.SetState(FSM2.EnemyState.Patrol);
        }

        if (stuckTimer > 1.5f)
        {
            rb.linearVelocity = Vector3.zero;
            SetNewPatrolPoint();
            fsm.SetState(FSM2.EnemyState.Patrol);
            stuckTimer = 0f;
        }
    }

    void MoveTo(Vector3 target, float moveSpeed)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0;

        if (dir.sqrMagnitude < 0.01f)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 moveDir = dir.normalized;

        rb.linearVelocity = moveDir * moveSpeed;

        transform.forward = moveDir;
    }

    void CheckIfStuck()
    {
        float movedDistance = Vector3.Distance(transform.position, lastPosition);

        if (movedDistance < 0.01f)
        {
            stuckTimer += Time.deltaTime;
        }
        else
        {
            stuckTimer = 0f;
        }

        lastPosition = transform.position;
    }

    void SetNewPatrolPoint()
    {
        Vector3 randomOffset;

        do
        {
            randomOffset = new Vector3(
                Random.Range(-patrolRadius, patrolRadius),
                0,
                Random.Range(-patrolRadius, patrolRadius)
            );
        }
        while (randomOffset.sqrMagnitude < 1f);

        patrolTarget = transform.position + randomOffset;
    }

    public void OnStateEnter(FSM2.EnemyState newState)
    {
        if (newState == FSM2.EnemyState.Flee)
        {
            stateTimer = 3f;
        }
    }
}