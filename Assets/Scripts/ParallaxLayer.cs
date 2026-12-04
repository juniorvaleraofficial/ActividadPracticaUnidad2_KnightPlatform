using UnityEngine;

[DefaultExecutionOrder(100)]
public class ParallaxLayer : MonoBehaviour
{
    [Header("Configuración del Parallax")]
    [SerializeField] private Transform cameraTransform;

    [SerializeField]
    [Range(0f, 1f)]
    private float parallaxFactor = 0.5f;

    private Vector3 initialPosition;
    private Vector3 initialCameraPosition;

    private void Start()
    {
        // Obtiene la cámara principal si no fue asignada.
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (cameraTransform == null)
        {
            enabled = false;
            return;
        }

        // Guarda las posiciones iniciales.
        initialPosition = transform.position;
        initialCameraPosition = cameraTransform.position;
    }

    private void LateUpdate()
    {
        // Calcula cuánto se ha desplazado la cámara.
        float displacement =
            cameraTransform.position.x -
            initialCameraPosition.x;

        // Desplaza el fondo según su factor de profundidad.
        transform.position = new Vector3(
            initialPosition.x + displacement * parallaxFactor,
            initialPosition.y,
            initialPosition.z
        );
    }
}