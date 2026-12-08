using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CoreBootstrap : MonoBehaviour
{
    [Header("Primera sala a cargar al iniciar")]
    public string initialRoomSceneName = "Egypt_Room";
    public string initialSpawnPointName = "SpawnPointEgypt";
    public RoomId initialRoom;

    [Header("Referencia al Player (de Core)")]
    public Transform playerTransform;

    void Start()
    {
        StartCoroutine(LoadInitialRoom());
    }

    private IEnumerator LoadInitialRoom()
    {
        AsyncOperation load = SceneManager.LoadSceneAsync(initialRoomSceneName, LoadSceneMode.Additive);
        yield return load;

        Scene newScene = SceneManager.GetSceneByName(initialRoomSceneName);
        SceneManager.SetActiveScene(newScene);

        GameObject spawnObj = GameObject.Find(initialSpawnPointName);
        if (spawnObj != null && playerTransform != null)
        {
            playerTransform.position = spawnObj.transform.position;
            playerTransform.rotation = spawnObj.transform.rotation;
        }

        if (RoomTracker.Instance != null)
            RoomTracker.Instance.SetCurrentRoom(initialRoom);
    }
}