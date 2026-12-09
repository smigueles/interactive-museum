using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider))]
public class TeleportTrigger : MonoBehaviour
{
    [Header("Escena a la que lleva este teleport")]
    public string destinationSceneName;
    public string destinationSpawnPointName = "SpawnPoint";

    [Header("Nombre a mostrar en el mensaje (ej: 'Grecia')")]
    public string displayName = "la sala";

    [Header("Sala a la que lleva este teleport (para el RoomTracker)")]
    public RoomId destinationRoom;

    [Header("Confirmación (en vez de teletransportar directo al tocar)")]
    public KeyCode confirmKey = KeyCode.E;
    public string promptFormat = "¿Entrar a {0}? [E]";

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
            TeleportPromptUI.Instance.Show(string.Format(promptFormat, displayName));
    }

    void OnTriggerStay(Collider other)
    {
        if (!playerInZone || !other.CompareTag("Player")) return;
        if (Input.GetKeyDown(confirmKey)) ConfirmTeleport();
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        playerInZone = false;
        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();
    }

    private void ConfirmTeleport()
    {
        playerInZone = false;
        lastTeleportTime = Time.time;
        if (TeleportPromptUI.Instance != null) TeleportPromptUI.Instance.Hide();

        if (FadeScreenController.Instance != null)
            FadeScreenController.Instance.FadeAndExecute(SceneTeleportRoutine);
        else
            StartCoroutine(SceneTeleportRoutine());
    }

    private IEnumerator SceneTeleportRoutine()
    {
        Transform playerTransform = playerInZoneTransform;
        CharacterController cc = playerInZoneCC;

        if (cc != null) cc.enabled = false;

        Scene previousScene = SceneManager.GetActiveScene();

        AsyncOperation load = SceneManager.LoadSceneAsync(destinationSceneName, LoadSceneMode.Additive);
        yield return load;

        Scene newScene = SceneManager.GetSceneByName(destinationSceneName);
        SceneManager.SetActiveScene(newScene);

        GameObject spawnObj = GameObject.Find(destinationSpawnPointName);
        if (spawnObj != null)
        {
            playerTransform.position = spawnObj.transform.position;
            playerTransform.rotation = spawnObj.transform.rotation;
        }
        else
        {
            Debug.LogWarning($"TeleportTrigger: no se encontró '{destinationSpawnPointName}' en la escena {destinationSceneName}");
        }

        if (cc != null) cc.enabled = true;

        if (RoomTracker.Instance != null)
            RoomTracker.Instance.SetCurrentRoom(destinationRoom);

        AsyncOperation unload = SceneManager.UnloadSceneAsync(previousScene);
        yield return unload;
    }
}