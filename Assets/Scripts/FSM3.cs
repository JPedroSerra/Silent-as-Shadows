using UnityEngine;

public class FSM3 : MonoBehaviour
{
    public enum EnemyState
    {
        Patrol,
        Idle,
        Call
    }

    public EnemyState currentState;

    EnemyController_Call controller;

    void Awake()
    {
        controller = GetComponent<EnemyController_Call>();
    }

    public void UpdateState(bool canSeePlayer)
    {
        if (canSeePlayer && currentState != EnemyState.Call)
        {
            SetState(EnemyState.Call);
        }
    }

    public void SetState(EnemyState newState)
    {
        currentState = newState;
        controller.OnStateEnter(newState);
    }
}