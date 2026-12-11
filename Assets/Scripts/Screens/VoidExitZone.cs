using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Salida "alocada": si el jugador se tira por acá (ej. el hueco de la
/// escalera hacia el vacío), lo saca directo del museo sin preguntar.
/// Es un trigger simple, sin raycast ni prompt — colocalo en el punto
/// donde antes caía al vacío.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class VoidExitZone : MonoBehaviour
{
    [Header("Escena del menú principal")]
    public string mainMenuSceneName = "MainMenu";

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}