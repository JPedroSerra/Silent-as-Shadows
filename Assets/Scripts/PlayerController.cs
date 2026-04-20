using UnityEngine;

public class PlayerController : MonoBehaviour
{
    PlayerModel model;
    PlayerView view;

    void Start()
    {
        model = GetComponent<PlayerModel>();
        view = GetComponent<PlayerView>();
    }

    void Update()
    {
        float hor = Input.GetAxis("Horizontal");
        float ver = Input.GetAxis("Vertical");

        Transform cam = Camera.main.transform;

        Vector3 forward = cam.forward;
        Vector3 right = cam.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        Vector3 dir = forward * ver + right * hor;

        model.Walk(dir);
    }

    void LateUpdate()
    {
        view.UpdateView(transform);
    }
}