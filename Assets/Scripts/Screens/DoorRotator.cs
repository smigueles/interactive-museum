using System.Collections;
using UnityEngine;

public class DoorRotator : MonoBehaviour
{
    [Header("Grados a rotar en Z para abrir (relativo a cómo arranca ESTA puerta)")]
    [Tooltip("Positivo o negativo según para qué lado tenga que abrir esta puerta en particular.")]
    public float openAngleOffset = 90f;

    [Header("Duración del movimiento (segundos)")]
    public float openDuration = 0.6f;

    [Header("Texto a mostrar (ej: 'la puerta')")]
    public string displayName = "la puerta";
    public string promptFormat = "¿Abrir {0}? [E]";

    [Header("Sonido")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip doorSound;

    private float closedZ;
    private bool isOpen = false;
    private Coroutine rotateCoroutine;

    void Awake()
    {
        closedZ = transform.localRotation.eulerAngles.z;
    }

    public string GetPrompt() => string.Format(promptFormat, displayName);

    public void ToggleDoor()
    {
        isOpen = !isOpen;

        if (audioSource != null && doorSound != null)
            audioSource.PlayOneShot(doorSound);

        if (rotateCoroutine != null) StopCoroutine(rotateCoroutine);
        float targetZ = isOpen ? closedZ + openAngleOffset : closedZ;
        rotateCoroutine = StartCoroutine(RotateDoor(targetZ));
    }

    private IEnumerator RotateDoor(float targetZ)
    {
        Quaternion startRot = transform.localRotation;
        Vector3 euler = startRot.eulerAngles;
        Quaternion targetRot = Quaternion.Euler(euler.x, euler.y, targetZ);

        float elapsed = 0f;
        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(startRot, targetRot, elapsed / openDuration);
            yield return null;
        }
        transform.localRotation = targetRot;
    }
}