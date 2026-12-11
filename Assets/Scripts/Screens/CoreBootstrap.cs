using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CoreBootstrap : MonoBehaviour
{
    [Header("Primera sala a cargar al iniciar")]
    public string initialRoomSceneName = "Room_Egypt";
    public string initialSpawnPointName = "SpawnPointEgypt";
    public RoomId initialRoom;

    [Header("Referencias al Player (de Core)")]
    public Transform playerTransform;
    public CharacterController playerController;
    public PlayerMovement playerMovement;

    void Start()
    {
        if (FadeScreenController.Instance != null)
            FadeScreenController.Instance.SetBlackInstant();

        StartCoroutine(LoadInitialRoom());
    }

    private IEnumerator LoadInitialRoom()
    {
        if (playerController != null) playerController.enabled = false;
        if (playerMovement != null) playerMovement.enabled = false;

        AsyncOperation load = SceneManager.LoadSceneAsync(initialRoomSceneName, LoadSceneMode.Additive);
        yield return load;

        Scene newScene = SceneManager.GetSceneByName(initialRoomSceneName);
        SceneManager.SetActiveScene(newScene);

        GameObject spawnObj = GameObject.Find(initialSpawnPointName);
        if (spawnObj != null && playerTransform != null)
        {
            playerTransform.position = spawnObj.transform.position;
            playerTransform.rotation = spawnObj.transform.rotation;
            if (FallRecovery.Instance != null)
                FallRecovery.Instance.UpdateSafePosition(playerTransform.position, playerTransform.rotation);
        }
        else
        {
            Debug.LogWarning($"CoreBootstrap: no se encontró '{initialSpawnPointName}' en {initialRoomSceneName}, o falta Player Transform.");
        }

        if (RoomTracker.Instance != null)
            RoomTracker.Instance.SetCurrentRoom(initialRoom);

        // Da tiempo a que la física registre los colliders recién cargados
        // antes de dejar que la gravedad/el movimiento actúen sobre el Player.
        Physics.SyncTransforms();
        yield return null;
        yield return new WaitForFixedUpdate();

        if (playerController != null) playerController.enabled = true;
        if (playerMovement != null) playerMovement.enabled = true;

        if (FadeScreenController.Instance != null)
            FadeScreenController.Instance.FadeIn();
    }
}