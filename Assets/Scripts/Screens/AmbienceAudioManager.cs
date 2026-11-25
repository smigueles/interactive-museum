using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

/// <summary>
/// Música ambiente por sala, con crossfade suave al cambiar. No sabe nada de
/// triggers ni de teletransportes: solo escucha a RoomTracker.OnRoomChanged.
/// Poné este componente en un GameObject persistente de tu escena (por ejemplo
/// junto a tus otros managers).
/// </summary>
public class AmbienceAudioManager : MonoBehaviour
{
    [Serializable]
    public struct RoomMusic
    {
        public RoomId room;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume;
    }

    [Header("Música por sala")]
    [SerializeField] private List<RoomMusic> roomMusicList;

    [Header("Crossfade")]
    [SerializeField] private float crossfadeDuration = 1.5f;

    [Header("Audio Mixer")]
    [Tooltip("Arrastrá el grupo 'Music' de tu MainMixer. Rutea las dos AudioSource que este script crea por código.")]
    [SerializeField] private AudioMixerGroup musicMixerGroup;

    private AudioSource sourceA;
    private AudioSource sourceB;
    private AudioSource activeSource;
    private Dictionary<RoomId, RoomMusic> musicByRoom;
    private Coroutine crossfadeRoutine;

    private void Awake()
    {
        sourceA = gameObject.AddComponent<AudioSource>();
        sourceB = gameObject.AddComponent<AudioSource>();

        foreach (var src in new[] { sourceA, sourceB })
        {
            src.loop = true;
            src.playOnAwake = false;
            src.volume = 0f;
            src.outputAudioMixerGroup = musicMixerGroup;
        }

        activeSource = sourceA;

        musicByRoom = new Dictionary<RoomId, RoomMusic>();
        foreach (var entry in roomMusicList)
        {
            musicByRoom[entry.room] = entry;
        }
    }

    private void OnEnable()
    {
        RoomTracker.OnRoomChanged += HandleRoomChanged;

        // Si el RoomTracker ya existe y ya tiene una sala asignada al activarse
        // este manager, arrancamos la música de esa sala sin esperar un cambio.
        if (RoomTracker.Instance != null)
        {
            HandleRoomChanged(RoomTracker.Instance.CurrentRoom);
        }
    }

    private void OnDisable()
    {
        RoomTracker.OnRoomChanged -= HandleRoomChanged;
    }

    private void HandleRoomChanged(RoomId newRoom)
    {
        if (!musicByRoom.TryGetValue(newRoom, out RoomMusic music) || music.clip == null)
        {
            Debug.LogWarning($"AmbienceAudioManager: no hay clip asignado para la sala {newRoom}.");
            return;
        }

        if (crossfadeRoutine != null) StopCoroutine(crossfadeRoutine);
        crossfadeRoutine = StartCoroutine(Crossfade(music));
    }

    private IEnumerator Crossfade(RoomMusic music)
    {
        AudioSource incoming = (activeSource == sourceA) ? sourceB : sourceA;
        AudioSource outgoing = activeSource;

        incoming.clip = music.clip;
        incoming.volume = 0f;
        incoming.Play();

        float targetVolume = music.volume;
        float elapsed = 0f;

        while (elapsed < crossfadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = crossfadeDuration > 0f ? elapsed / crossfadeDuration : 1f;

            incoming.volume = Mathf.Lerp(0f, targetVolume, t);
            outgoing.volume = Mathf.Lerp(outgoing.volume, 0f, t);

            yield return null;
        }

        incoming.volume = targetVolume;
        outgoing.volume = 0f;
        outgoing.Stop();

        activeSource = incoming;
        crossfadeRoutine = null;
    }
}