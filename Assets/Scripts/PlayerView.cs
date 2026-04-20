using UnityEngine;

public class PlayerView : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Vector3 shoulderOffset = new Vector3(0.5f, 1.6f, -3f);

    [SerializeField] private float mouseSensitivity = 200f;

    float yaw;   // rotación horizontal (Y)
    float pitch; // rotación vertical (X)

    public void UpdateView(Transform player)
    {
        // INPUT MOUSE
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        yaw += mouseX;
        pitch -= mouseY;

        // limitar vertical (evita que se dé vuelta)
        pitch = Mathf.Clamp(pitch, -40f, 60f);

        // ROTACIÓN DEL PLAYER (solo eje Y)
        player.rotation = Quaternion.Euler(0f, yaw, 0f);

        // ROTACIÓN DE LA CÁMARA
        Quaternion camRotation = Quaternion.Euler(pitch, yaw, 0f);

        // POSICIÓN: detrás del hombro
        cameraTransform.position = player.position + camRotation * shoulderOffset;

        // MISMA DIRECCIÓN
        cameraTransform.rotation = camRotation;
    }
}