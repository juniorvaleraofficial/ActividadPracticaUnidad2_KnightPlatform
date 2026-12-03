using UnityEngine;
using UnityEngine.SceneManagement;

public class FallDeath : MonoBehaviour
{
    [Header("Límite de caída")]
    [SerializeField] private float deathY = -10f;

    private void Update()
    {
        // Comprueba si el jugador ha caído al vacío.
        if (transform.position.y < deathY)
        {
            ReiniciarNivel();
        }
    }

    private void ReiniciarNivel()
    {
        // Restablece la velocidad normal del juego.
        Time.timeScale = 1f;

        // Reinicia la escena actual.
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }
}