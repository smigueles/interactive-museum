using UnityEngine;

public class FallRecovery : MonoBehaviour
{
    public static FallRecovery Instance { get; private set; }

    [Header("Referencias del Player")]
    public Transform playerTransform;
    public CharacterController playerController;

    [Header("Cuántos metros por debajo del último punto seguro se considera 'se cayó'")]
    public float fallThreshold = 10f;

    private Vector3 lastSafePosition;
    private Quaternion lastSafeRotation;
    private bool hasSafePosition = false;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (!hasSafePosition || playerTransform == null) return;

        if (playerTransform.position.y < lastSafePosition.y - fallThreshold)
        {
            RecoverPlayer();
        }
    }

    /// <summary>
    /// Llamar esto cada vez que el Player queda parado en un lugar válido
    /// (spawn inicial, llegada por portal, etc.).
    /// </summary>
    public void UpdateSafePosition(Vector3 pos, Quaternion rot)
    {
        lastSafePosition = pos;
        lastSafeRotation = rot;
        hasSafePosition = true;
    }

    private void RecoverPlayer()
    {
        Debug.LogWarning("FallRecovery: el Player se cayó, reubicando en el último punto seguro.");

        if (playerController != null) playerController.enabled = false;
        playerTransform.position = lastSafePosition;
        playerTransform.rotation = lastSafeRotation;
        if (playerController != null) playerController.enabled = true;
    }
}