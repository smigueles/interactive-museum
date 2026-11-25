using UnityEngine;

/// <summary>
/// Poné este script en un BoxCollider (Is Trigger = true) dentro de la sala actual,
/// por ejemplo pegado a una de las paredes o en el lugar del vano que cerraste.
///
/// Ya NO teletransporta automáticamente al tocar: al entrar muestra un cartel
/// de confirmación (TeleportPromptUI), y solo teletransporta si mientras estás
/// parado ahí apretás confirmKey. Si te vas sin confirmar, el cartel
/// desaparece y hay que volver a entrar para que reaparezca.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class TeleportTrigger : MonoBehaviour
{
    [Header("A dónde teletransporta")]
    public Transform destinationSpawnPoint; // objeto vacío ubicado en la entrada de la otra sala

    [Header("Sala a la que lleva este teleport")]
    public RoomId destinationRoom;

    [Header("Confirmación (en vez de teletransportar directo al tocar)")]
    [Tooltip("Tecla para confirmar el cambio de sala mientras estás parado en la zona.")]
    public KeyCode confirmKey = KeyCode.E;

    [Tooltip("Usa {0} para el nombre de la sala destino.")]
    public string promptFormat = "¿Entrar a {0}? [E]";

    [Header("Mensaje opcional de transición (va al Debug.Log por ahora)")]
    [TextArea(2, 3)] public string transitionMessage;

    [Header("Evitar reaccionar justo después de teletransportar a otra zona pegada")]
    public float cooldownSeconds = 1f;
    private float lastTeleportTime = -999f;

    private bool playerInZone = false;
    private Transform playerInZoneTransform;
    private CharacterController playerInZoneCC;

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (Time.time - lastTeleportTime < cooldownSeconds) return;

        playerInZone = true;
        playerInZoneTransform = other.transform;
        playerInZoneCC = other.GetComponent<CharacterController>();

        if (TeleportPromptUI.Instance != null)
        {
            TeleportPromptUI.Instance.Show(string.Format(promptFormat, destinationRoom));
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (!playerInZone || !other.CompareTag("Player")) return;

        if (Input.GetKeyDown(confirmKey))
        {
            ConfirmTeleport();
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInZone = false;
        playerInZoneTransform = null;
        playerInZoneCC = null;

        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();
    }

    private void ConfirmTeleport()
    {
        lastTeleportTime = Time.time;
        playerInZone = false;

        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();

        Debug.Log("Anda");

        // Guardamos referencias necesarias ANTES de que empiece el fade
        Transform pt = playerInZoneTransform;
        CharacterController cc = playerInZoneCC;

        if (!string.IsNullOrEmpty(transitionMessage))
            Debug.Log($"[Teleport] {transitionMessage}");

        if (FadeScreenController.Instance != null)
        {
            FadeScreenController.Instance.FadeAndExecute(() => TeleportPlayer(pt, cc));
        }
        else
        {
            // Si no hay FadeScreenController en la escena, teletransporta igual sin fade
            TeleportPlayer(pt, cc);
        }
    }

    private void TeleportPlayer(Transform playerTransform, CharacterController cc)
    {
        if (destinationSpawnPoint == null)
        {
            Debug.LogWarning("TeleportTrigger: falta asignar el destinationSpawnPoint.");
            return;
        }

        // Si el Player usa CharacterController, hay que desactivarlo antes de mover
        // el Transform directamente, porque CharacterController pisa la posición
        // manual si está activo (es lo que suele romper teletransportes a mitad de frame).
        if (cc != null) cc.enabled = false;

        playerTransform.position = destinationSpawnPoint.position;
        playerTransform.rotation = destinationSpawnPoint.rotation;

        if (cc != null) cc.enabled = true;

        // Avisamos el cambio de sala justo cuando el jugador ya está parado
        // en el destino. El TeleportTrigger no sabe qué hace nadie con este aviso
        // (audio, luces, lo que sea) — solo informa.
        if (RoomTracker.Instance != null)
        {
            RoomTracker.Instance.SetCurrentRoom(destinationRoom);
        }
        else
        {
            Debug.LogWarning("TeleportTrigger: no hay un RoomTracker en la escena, no se pudo avisar el cambio de sala.");
        }
    }
}