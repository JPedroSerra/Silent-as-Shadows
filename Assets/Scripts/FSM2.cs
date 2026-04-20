using UnityEngine;

public class FSM2 : MonoBehaviour
{
    public enum EnemyState
    {
        Patrol,
        Idle,
        Flee
    }

    public EnemyState currentState;

    EnemyController_Flee controller;

    void Awake()
    {
        controller = GetComponent<EnemyController_Flee>();
    }

    public void UpdateState(bool canSeePlayer)
    {
        if (canSeePlayer && currentState != EnemyState.Flee)
        {
            SetState(EnemyState.Flee);
        }
    }

    public void SetState(EnemyState newState)
    {
        currentState = newState;
        controller.OnStateEnter(newState);
    }
}