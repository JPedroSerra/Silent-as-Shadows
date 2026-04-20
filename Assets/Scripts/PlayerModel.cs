using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerModel : MonoBehaviour
{
    Rigidbody rb;
    [SerializeField] private int speed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void Walk(Vector3 dir)
    {
        rb.linearVelocity = dir * speed;
    }
}
