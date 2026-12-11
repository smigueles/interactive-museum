using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportPortal : MonoBehaviour
{
    [Header("Escena destino")]
    public string destinationSceneName;
    public string destinationSpawnPointName = "SpawnPoint";
    public RoomId destinationRoom;

    [Header("Texto a mostrar (ej: 'Grecia')")]
    public string displayName = "la sala";
    public string promptFormat = "¿Entrar a {0}? [E]";

    [Header("Highlight visual opcional al mirarlo (mismo criterio que Sculpture)")]
    public Renderer[] highlightRenderers;
    public Color highlightColor = new Color(1f, 0.85f, 0.4f);
    private Color[] originalColors;

    private bool isTeleporting = false;
    public bool IsTeleporting => isTeleporting;

    void Awake()
    {
        if (highlightRenderers != null && highlightRenderers.Length > 0)
        {
            originalColors = new Color[highlightRenderers.Length];
            for (int i = 0; i < highlightRenderers.Length; i++)
                if (highlightRenderers[i] != null)
                    originalColors[i] = highlightRenderers[i].material.color;
        }
    }

    public void SetHighlight(bool on)
    {
        if (highlightRenderers == null) return;
        for (int i = 0; i < highlightRenderers.Length; i++)
        {
            if (highlightRenderers[i] == null) continue;
            highlightRenderers[i].material.color = on ? highlightColor : originalColors[i];
        }
    }

    public string GetPrompt() => string.Format(promptFormat, displayName);

    public void RequestTeleport(Transform playerTransform, CharacterController cc)
    {
        if (isTeleporting) return;
        isTeleporting = true;

        if (FadeScreenController.Instance != null)
            FadeScreenController.Instance.FadeAndExecute(() => SceneTeleportRoutine(playerTransform, cc));
        else
            StartCoroutine(SceneTeleportRoutine(playerTransform, cc));
    }

    private IEnumerator SceneTeleportRoutine(Transform playerTransform, CharacterController cc)
    {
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
            if (FallRecovery.Instance != null)
                FallRecovery.Instance.UpdateSafePosition(playerTransform.position, playerTransform.rotation);
        }
        else
        {
            Debug.LogWarning($"TeleportPortal: no se encontró '{destinationSpawnPointName}' en la escena {destinationSceneName}");
        }

        if (RoomTracker.Instance != null)
            RoomTracker.Instance.SetCurrentRoom(destinationRoom);

        // Da tiempo a que la física registre los colliders de la sala recién
        // cargada antes de reactivar el movimiento del Player (evita que
        // atraviese el piso si la carga terminó "demasiado rápido").
        Physics.SyncTransforms();
        yield return null;
        yield return new WaitForFixedUpdate();

        if (cc != null) cc.enabled = true;

        AsyncOperation unload = SceneManager.UnloadSceneAsync(previousScene);
        yield return unload;

        isTeleporting = false;
    }
}