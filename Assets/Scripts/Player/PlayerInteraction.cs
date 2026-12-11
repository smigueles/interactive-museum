using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 7f;
    public Camera playerCamera;

    [Header("Tecla para mostrar el tooltip de escultura (mantener apretada)")]
    public KeyCode interactKey = KeyCode.F;

    [Header("Tecla para confirmar (guardar en diario / entrar al portal / interactuar con NPC)")]
    public KeyCode confirmKey = KeyCode.E;

    [Header("UI de tooltip (escultura)")]
    public GameObject tooltipPanel;
    public TMPro.TextMeshProUGUI tooltipText;

    [Header("Referencia propia, para pasarle el teletransporte al portal")]
    public CharacterController characterController;

    private Sculpture currentSculpture;
    private TeleportPortal currentPortal;
    private NPCInteractableWalker currentNpc;
    private string lastHitName = "";

    private void OnEnable()
    {
        currentSculpture = null;
        currentPortal = null;
        currentNpc = null;
    }

    void Update()
    {
        if (playerCamera == null) return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.red);

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            Sculpture sculpture = hit.collider.GetComponentInParent<Sculpture>();
            TeleportPortal portal = sculpture == null ? hit.collider.GetComponentInParent<TeleportPortal>() : null;
            NPCInteractableWalker npc = (sculpture == null && portal == null) ? hit.collider.GetComponentInParent<NPCInteractableWalker>() : null;

            if (hit.collider.name != lastHitName)
            {
                lastHitName = hit.collider.name;
                string found = sculpture != null ? sculpture.SculptureName
                              : portal != null ? "Portal:" + portal.displayName
                              : npc != null ? "NPC:" + npc.displayName
                              : "NINGUNA";
                Debug.Log($"Raycast pegó en '{hit.collider.name}' | Encontrado: {found}");
            }

            if (sculpture != null)
            {
                HandlePortalExit();
                HandleNpcExit();
                HandleSculpture(sculpture);
                return;
            }

            if (portal != null && !portal.IsTeleporting)
            {
                HandleSculptureExit();
                HandleNpcExit();
                HandlePortal(portal);
                return;
            }

            if (npc != null)
            {
                HandleSculptureExit();
                HandlePortalExit();
                HandleNpc(npc);
                return;
            }
        }

        HandleSculptureExit();
        HandlePortalExit();
        HandleNpcExit();
    }

    private void HandleSculpture(Sculpture sculpture)
    {
        if (sculpture != currentSculpture)
        {
            if (currentSculpture != null) currentSculpture.SetHighlight(false);
            currentSculpture = sculpture;
            currentSculpture.SetHighlight(true);
            HideTooltip();

            if (CrosshairController.Instance != null) CrosshairController.Instance.SetActive(true);
        }

        if (Input.GetKey(interactKey))
            ShowTooltip(sculpture.GetTooltip());
        else
            HideTooltip();

        if (Input.GetKeyDown(confirmKey) && JournalManager.Instance != null)
            JournalManager.Instance.AddEntry(sculpture.SculptureName, sculpture.GetTooltip());
    }

    private void HandleSculptureExit()
    {
        if (currentSculpture == null) return;
        currentSculpture.SetHighlight(false);
        currentSculpture = null;
        HideTooltip();

        if (currentPortal == null && CrosshairController.Instance != null)
            CrosshairController.Instance.SetActive(false);
    }

    private void HandlePortal(TeleportPortal portal)
    {
        if (portal != currentPortal)
        {
            if (currentPortal != null) currentPortal.SetHighlight(false);
            currentPortal = portal;
            currentPortal.SetHighlight(true);

            if (CrosshairController.Instance != null)
                CrosshairController.Instance.SetVisible(false); // crosshair oculto del todo mientras se ve el cartel

            if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Show(portal.GetPrompt());
        }

        if (Input.GetKeyDown(confirmKey))
        {
            if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();

            portal.SetHighlight(false);
            portal.RequestTeleport(transform, characterController);
            currentPortal = null;
        }
    }

    private void HandlePortalExit()
    {
        if (currentPortal == null) return;
        currentPortal.SetHighlight(false);
        currentPortal = null;
        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();

        if (CrosshairController.Instance != null)
            CrosshairController.Instance.SetVisible(true); // vuelve a aparecer al dejar de mirar el portal
    }

    private void HandleNpc(NPCInteractableWalker npc)
    {
        if (npc != currentNpc)
        {
            currentNpc = npc;

            if (CrosshairController.Instance != null)
                CrosshairController.Instance.SetVisible(false);

            if (npc.CanInteract())
            {
                if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Show(npc.GetPrompt());
            }
        }

        if (Input.GetKeyDown(confirmKey) && npc.CanInteract())
        {
            npc.Interact();
            if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();
            currentNpc = null; // para que si lo seguís mirando, no se re-muestre hasta que vuelva a "entrar" en detección
        }
    }

    private void HandleNpcExit()
    {
        if (currentNpc == null) return;
        currentNpc = null;
        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();

        if (CrosshairController.Instance != null)
            CrosshairController.Instance.SetVisible(true);
    }

    void ShowTooltip(string text)
    {
        if (tooltipPanel != null) tooltipPanel.SetActive(true);
        if (tooltipText != null) tooltipText.text = text;

        if (CrosshairController.Instance != null)
            CrosshairController.Instance.SetVisible(false);
    }

    void HideTooltip()
    {
        if (tooltipPanel != null) tooltipPanel.SetActive(false);

        if (CrosshairController.Instance != null)
        {
            CrosshairController.Instance.SetVisible(true);
            CrosshairController.Instance.SetHintVisible(currentSculpture != null);
        }
    }

    public void ForceHideInteractionUI()
    {
        if (tooltipPanel != null) tooltipPanel.SetActive(false);

        if (CrosshairController.Instance != null)
        {
            CrosshairController.Instance.SetActive(false);
            CrosshairController.Instance.SetVisible(true);
        }

        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();
    }
}