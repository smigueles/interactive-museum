using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Controla las transiciones entre snapshots del Audio Mixer (mezcla normal
/// vs. pausada/diario). Centraliza esto en un solo lugar para que
/// PauseMenuManager y JournalManager no tengan que saber nada de mixers,
/// solo avisar "ahora estamos en pausa" / "ahora volvimos a jugar".
/// </summary>
public class AudioMixerController : MonoBehaviour
{
    public static AudioMixerController Instance { get; private set; }

    [Header("Snapshots (arrastrá los assets de snapshot del Audio Mixer)")]
    [SerializeField] private AudioMixerSnapshot defaultSnapshot;
    [SerializeField] private AudioMixerSnapshot pausedSnapshot;

    [SerializeField] private float transitionDuration = 0.4f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void GoToDefault()
    {
        if (defaultSnapshot != null) defaultSnapshot.TransitionTo(transitionDuration);
    }

    public void GoToPaused()
    {
        if (pausedSnapshot != null) pausedSnapshot.TransitionTo(transitionDuration);
    }
}