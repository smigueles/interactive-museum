using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Salida del recorrido por raycast (mismo criterio que Sculpture/Portal/NPC/Door):
/// mirás el objeto, aparece el cartel, confirmás con E y volvés al menú principal.
/// Necesita un Collider (no hace falta que sea Trigger) en este GameObject o un hijo,
/// para que el raycast de PlayerInteraction lo detecte.
/// </summary>
public class ExitTourTrigger : MonoBehaviour
{
    [Header("Escena del menú principal")]
    public string mainMenuSceneName = "MainMenu";

    [Header("Texto del prompt")]
    public string displayName = "el museo";
    public string promptFormat = "¿Salir de {0}? [E]";

    public string GetPrompt() => string.Format(promptFormat, displayName);

    public void ConfirmExit()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}