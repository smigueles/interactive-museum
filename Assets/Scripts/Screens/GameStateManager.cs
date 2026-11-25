using UnityEngine;

/// <summary>
/// Estado global del juego, en reemplazo de los booleanos sueltos
/// (isPaused, etc.) repartidos entre IntroScreenManager, PauseMenuManager
/// y JournalManager.
/// </summary>
public enum GameState { Intro, Playing, Paused, Journal }

public class GameStateManager : MonoBehaviour
{
    private static GameStateManager instance;

    public static GameStateManager Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("GameStateManager");
                instance = go.AddComponent<GameStateManager>();
            }
            return instance;
        }
    }

    public GameState CurrentState { get; private set; } = GameState.Playing;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;
    }
}