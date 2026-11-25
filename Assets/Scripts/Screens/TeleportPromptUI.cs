using UnityEngine;
using TMPro;

/// <summary>
/// Cartel chico de confirmación ("¿Entrar a Grecia? [E]") que aparece cuando
/// el jugador entra en la zona de un TeleportTrigger, y desaparece si se aleja
/// sin confirmar. Un solo panel compartido por todos los TeleportTrigger de
/// la escena (como CrosshairController o JournalManager).
/// </summary>
public class TeleportPromptUI : MonoBehaviour
{
    public static TeleportPromptUI Instance { get; private set; }

    [SerializeField] private GameObject promptPanel;
    [SerializeField] private TextMeshProUGUI promptText;

    private UIPanelAnimator promptPanelAnimator;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (promptPanel != null)
        {
            promptPanelAnimator = promptPanel.GetComponent<UIPanelAnimator>();
            promptPanel.SetActive(false);
        }
    }

    public void Show(string message)
    {
        if (promptText != null) promptText.text = message;

        if (promptPanelAnimator != null) promptPanelAnimator.Show();
        else if (promptPanel != null) promptPanel.SetActive(true);
    }

    public void Hide()
    {
        if (promptPanelAnimator != null) promptPanelAnimator.Hide();
        else if (promptPanel != null) promptPanel.SetActive(false);
    }
}