using System;
using UnityEngine;

public enum RoomId
{
    Hall,
    Egipto,
    Grecia,
    Renaissance
}

/// <summary>
/// Única fuente de verdad de "en qué sala está el jugador ahora". No sabe nada
/// de audio, ni de luces, ni de nada más: solo guarda el estado y avisa cuando
/// cambia, para que cualquier otro sistema (AmbienceAudioManager, luces, etc.)
/// se entere sin que quien cambia de sala (el TeleportTrigger) tenga que
/// conocer a esos otros sistemas.
/// </summary>
public class RoomTracker : MonoBehaviour
{
    public static RoomTracker Instance { get; private set; }

    [SerializeField] private RoomId startingRoom = RoomId.Hall;

    public RoomId CurrentRoom { get; private set; }

    /// <summary>Se dispara cada vez que la sala actual cambia, con la nueva sala.</summary>
    public static event Action<RoomId> OnRoomChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        CurrentRoom = startingRoom;
    }

    public void SetCurrentRoom(RoomId room)
    {
        if (room == CurrentRoom) return; // evita reprocesar si por algún motivo se llama dos veces con la misma sala

        CurrentRoom = room;
        OnRoomChanged?.Invoke(room);
    }
}