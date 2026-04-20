using UnityEngine;

public class EnemyController_Call : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform ally; // ← compañero
    [SerializeField] private LineOfSight los;
    [SerializeField] private FSM3 fsm;

    [Header("Movement")]
    [SerializeField] private float speed = 4f;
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
            fsm = GetComponent<FSM3>();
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
            case FSM3.EnemyState.Patrol:
                Patrol();
                break;

            case FSM3.EnemyState.Idle:
                Idle();
                break;

            case FSM3.EnemyState.Call:
                CallAlly();
                break;
        }
    }

    // -------- PATROL --------
    void Patrol()
    {
        MoveTo(patrolTarget);

        if (Vector3.Distance(transform.position, patrolTarget) < 0.5f)
        {
            rb.linearVelocity = Vector3.zero;
            stateTimer = 4f;
            fsm.SetState(FSM3.EnemyState.Idle);
        }

        if (stuckTimer > 1.5f)
        {
            rb.linearVelocity = Vector3.zero;
            SetNewPatrolPoint();
            stuckTimer = 0f;
        }
    }

    // -------- IDLE --------
    void Idle()
    {
        rb.linearVelocity = Vector3.zero;

        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            SetNewPatrolPoint();
            fsm.SetState(FSM3.EnemyState.Patrol);
        }
    }

    // -------- CALL --------
    void CallAlly()
    {
        if (ally == null)
        {
            // fallback si no hay aliado
            fsm.SetState(FSM3.EnemyState.Patrol);
            return;
        }

        MoveTo(ally.position);

        // llegó al aliado
        if (Vector3.Distance(transform.position, ally.position) < 1f)
        {
            SetNewPatrolPoint();
            fsm.SetState(FSM3.EnemyState.Patrol);
        }

        // anti-atasco
        if (stuckTimer > 1.5f)
        {
            rb.linearVelocity = Vector3.zero;
            SetNewPatrolPoint();
            fsm.SetState(FSM3.EnemyState.Patrol);
            stuckTimer = 0f;
        }
    }

    // -------- MOVIMIENTO --------
    void MoveTo(Vector3 target)
    {
        Vector3 dir = target - transform.position;
        dir.y = 0;

        if (dir.sqrMagnitude < 0.01f)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 moveDir = dir.normalized;

        rb.linearVelocity = moveDir * speed;
        transform.forward = moveDir;
    }

    // -------- STUCK --------
    void CheckIfStuck()
    {
        float moved = Vector3.Distance(transform.position, lastPosition);

        if (moved < 0.01f)
            stuckTimer += Time.deltaTime;
        else
            stuckTimer = 0f;

        lastPosition = transform.position;
    }

    // -------- PATROL POINT --------
    void SetNewPatrolPoint()
    {
        Vector3 offset;

        do
        {
            offset = new Vector3(
                Random.Range(-patrolRadius, patrolRadius),
                0,
                Random.Range(-patrolRadius, patrolRadius)
            );
        }
        while (offset.sqrMagnitude < 1f);

        patrolTarget = transform.position + offset;
    }

    // -------- EVENTO FSM --------
    public void OnStateEnter(FSM3.EnemyState newState)
    {
        // no necesitas timer especial acá por ahora
    }
}