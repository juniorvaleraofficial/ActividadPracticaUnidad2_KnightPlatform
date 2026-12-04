using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Objetivo de la cámara")]
    [SerializeField] private Transform player;

    [Header("Suavizado del movimiento")]
    [SerializeField] private float smoothTime = 0.25f;

    [Header("Límites horizontales")]
    [SerializeField] private float minX = 0f;
    [SerializeField] private float maxX = 30f;

    private Vector3 velocity = Vector3.zero;

    // Actualiza la cámara después del movimiento del jugador.
    private void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        // Limita el desplazamiento horizontal.
        float targetX = Mathf.Clamp(
            player.position.x,
            minX,
            maxX
        );

        // Conserva la altura y profundidad de la cámara.
        Vector3 targetPosition = new Vector3(
            targetX,
            transform.position.y,
            transform.position.z
        );

        // Realiza un seguimiento suave del jugador.
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref velocity,
            smoothTime
        );
    }
}