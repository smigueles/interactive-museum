using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Igual que TeleportTrigger, pero en vez de teletransportar a otra sala,
/// ofrece salir del recorrido y volver al menú principal.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class ExitTourTrigger : MonoBehaviour
{
    [Header("Escena del menú principal")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Confirmación")]
    public KeyCode confirmKey = KeyCode.E;
    public string promptMessage = "¿Salir del recorrido? [E]";

    private bool playerInZone = false;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInZone = true;

        if (TeleportPromptUI.Instance != null)
            TeleportPromptUI.Instance.Show(promptMessage);
    }

    void OnTriggerStay(Collider other)
    {
        if (!playerInZone || !other.CompareTag("Player")) return;

        if (Input.GetKeyDown(confirmKey))
        {
            ConfirmExit();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInZone = false;

        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();
    }

    private void ConfirmExit()
    {
        playerInZone = false;
        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();

        Time.timeScale = 1f; // importante: si estabas en pausa/diario, restaurar antes de cambiar de escena
        SceneManager.LoadScene(mainMenuSceneName);
    }
}