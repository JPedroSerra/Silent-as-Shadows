using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private LineOfSight los;
    [SerializeField] private FSM fsm;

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
            fsm = GetComponent<FSM>();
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
            case FSM.EnemyState.Patrol:
                Patrol();
                break;

            case FSM.EnemyState.Idle:
                Idle();
                break;

            case FSM.EnemyState.Pursuit:
                Pursue();
                break;
        }
    }

    void Patrol()
    {
        MoveTo(patrolTarget);

        if (Vector3.Distance(transform.position, patrolTarget) < 0.5f)
        {
            rb.linearVelocity = Vector3.zero;
            stateTimer = 4f;
            fsm.SetState(FSM.EnemyState.Idle);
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
            fsm.SetState(FSM.EnemyState.Patrol);
        }
    }

    void Pursue()
    {
        MoveTo(player.position);

        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            SetNewPatrolPoint();
            fsm.SetState(FSM.EnemyState.Patrol);
        }
    }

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

    void CheckIfStuck()
    {
        float moved = Vector3.Distance(transform.position, lastPosition);

        if (moved < 0.01f)
            stuckTimer += Time.deltaTime;
        else
            stuckTimer = 0f;

        lastPosition = transform.position;
    }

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

    public void OnStateEnter(FSM.EnemyState newState)
    {
        if (newState == FSM.EnemyState.Pursuit)
            stateTimer = 3f;
    }

    // -------- MUERTE DEL JUGADOR --------
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}