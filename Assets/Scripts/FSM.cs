using UnityEngine;

public class FSM : MonoBehaviour
{
    public enum EnemyState
    {
        Patrol,
        Idle,
        Pursuit
    }

    public EnemyState currentState;

    EnemyController controller;

    void Awake()
    {
        controller = GetComponent<EnemyController>();
    }

    public void UpdateState(bool canSeePlayer)
    {
        if (canSeePlayer && currentState != EnemyState.Pursuit)
        {
            SetState(EnemyState.Pursuit);
        }
    }

    public void SetState(EnemyState newState)
    {
        currentState = newState;
        controller.OnStateEnter(newState);
    }
}