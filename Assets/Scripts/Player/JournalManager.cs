using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// Guarda las esculturas que el jugador "coleccionó" apretando E al mirarlas,
/// y las muestra como lista en un panel al apretar Tab.
/// Es un Singleton simple: un solo JournalManager por escena.
///
/// Mientras el panel está abierto, congela el juego igual que PauseMenuManager:
/// Time.timeScale = 0, bloquea movimiento/mouse look/interacción, y libera el
/// cursor. Usa el mismo GameStateManager para no pisarse con la pausa (no se
/// puede abrir el diario en medio de la pausa, ni viceversa).
/// </summary>
public class JournalManager : MonoBehaviour
{
    public static JournalManager Instance { get; private set; }

    [Header("UI de la bitácora")]
    public GameObject journalPanel;       // panel que se prende/apaga con Tab
    public TextMeshProUGUI journalContent; // texto único donde listamos todo lo guardado
    public KeyCode toggleKey = KeyCode.Tab;

    [Header("Referencias a bloquear mientras el diario está abierto")]
    public MonoBehaviour playerMovementScript; // tu script de movimiento FPS (PlayerMovement)
    public MonoBehaviour mouseLookScript;      // la rotación de cámara (MouseLook), es un script APARTE
    public PlayerInteraction playerInteraction;

    private readonly List<string> savedNames = new List<string>();
    private readonly Dictionary<string, string> entries = new Dictionary<string, string>();

    void Awake()
    {
        // Singleton básico: si ya hay uno, este se destruye (evita duplicados entre salas)
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (journalPanel != null) journalPanel.SetActive(false);
    }

    void Update()
    {
        // No abrir/cerrar el diario mientras la intro está activa, ni mientras
        // el juego está en pausa (mismo criterio que PauseMenuManager usa para
        // ignorar Esc durante la intro).
        GameState state = GameStateManager.Instance.CurrentState;
        if (state == GameState.Intro || state == GameState.Paused) return;

        if (Input.GetKeyDown(toggleKey))
        {
            if (state == GameState.Journal) Close();
            else Open();
        }
    }

    public void Open()
    {
        GameStateManager.Instance.SetState(GameState.Journal);

        if (journalPanel != null) journalPanel.SetActive(true);

        Time.timeScale = 0f; // congela el juego, igual que la pausa

        SetPlayerControlsEnabled(false);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        RefreshUI();
    }

    public void Close()
    {
        GameStateManager.Instance.SetState(GameState.Playing);

        if (journalPanel != null) journalPanel.SetActive(false);

        Time.timeScale = 1f;

        SetPlayerControlsEnabled(true);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void SetPlayerControlsEnabled(bool enabled)
    {
        if (playerMovementScript != null) playerMovementScript.enabled = enabled;
        if (mouseLookScript != null) mouseLookScript.enabled = enabled;
        if (playerInteraction != null) playerInteraction.enabled = enabled;
    }

    /// <summary>
    /// Agrega una pieza a la bitácora. Si ya estaba guardada, no la duplica.
    /// </summary>
    public void AddEntry(string sculptureName, string tooltipText)
    {
        if (entries.ContainsKey(sculptureName)) return; // ya la tenía

        entries[sculptureName] = tooltipText;
        savedNames.Add(sculptureName);

        // feedback simple en consola; si querés, acá podés disparar un sonido o un popup de "¡guardado!"
        Debug.Log($"Bitácora: se guardó '{sculptureName}' ({savedNames.Count} piezas en total)");
    }

    private void RefreshUI()
    {
        if (journalContent == null) return;

        if (savedNames.Count == 0)
        {
            journalContent.text = "Todavía no guardaste ninguna pieza.\nMirá una estatua y apretá E.";
            return;
        }

        string result = "";
        foreach (string name in savedNames)
        {
            result += $"{entries[name]}\n\n";
        }
        journalContent.text = result;
    }

    public int EntryCount => savedNames.Count;
}