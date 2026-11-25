using UnityEngine;

/// <summary>
/// Clase base abstracta para todas las esculturas del museo.
/// Contiene los datos comunes a cualquier era (nombre, tooltip base)
/// y el contrato que el sistema de raycast/tooltip espera.
/// Cada era hereda esto y agrega SU PROPIO scope de datos.
///
/// El highlight funciona intensificando la Light propia de cada pieza
/// (todas las piezas del museo tienen una luz individual asignada).
/// </summary>
public abstract class Sculpture : MonoBehaviour
{
    [Header("Datos generales (todas las esculturas)")]
    [SerializeField] protected string sculptureName;

    [SerializeField, TextArea(2, 5)]
    protected string baseTooltip;

    [Header("Highlight por luz")]
    [Tooltip("Luz puntual propia de esta pieza (dentro del mismo objeto o un hijo).")]
    [SerializeField] private Light pieceLight;

    [Tooltip("Cuánto se multiplica la intensidad original de la luz en el punto máximo del highlight. 1 = sin cambio, 2 = el doble de intensa.")]
    [SerializeField] private float lightIntensityMultiplier = 3f;

    [Tooltip("Opcional: tiñe la luz hacia este color al resaltar. Dejar el canal Alpha en 0 para no tocar el color, solo la intensidad.")]
    [SerializeField] private Color lightHighlightColorTint = new Color(0.98f, 0.96f, 0.9f);

    [Tooltip("Duración del fade al prender/apagar el highlight, en segundos.")]
    [SerializeField] private float transitionDuration = 0.18f;

    private Coroutine highlightCoroutine;
    private float currentBlend = 0f; // 0 = sin highlight, 1 = highlight completo

    // Valores originales de la luz, cacheados una sola vez en Awake.
    private float originalLightIntensity;
    private Color originalLightColor;

    public string SculptureName => sculptureName;

    protected virtual void Awake()
    {
        if (pieceLight == null)
        {
            Debug.LogWarning($"{sculptureName}: no tiene una pieceLight asignada, el highlight no va a funcionar.");
            return;
        }

        originalLightIntensity = pieceLight.intensity;
        originalLightColor = pieceLight.color;
    }

    /// <summary>
    /// Prende o apaga el resaltado visual, con un fade suave (no es un on/off de golpe):
    /// intensifica la pieceLight de esta pieza, interpolando desde su intensidad
    /// original hasta intensidad * lightIntensityMultiplier.
    /// </summary>
    public void SetHighlight(bool active)
    {
        if (pieceLight == null) return;

        if (highlightCoroutine != null) StopCoroutine(highlightCoroutine);
        highlightCoroutine = StartCoroutine(AnimateHighlight(active));
    }

    private System.Collections.IEnumerator AnimateHighlight(bool active)
    {
        float targetBlend = active ? 1f : 0f;
        float startBlend = currentBlend;

        float elapsed = 0f;
        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = transitionDuration > 0f ? elapsed / transitionDuration : 1f;
            currentBlend = Mathf.Lerp(startBlend, targetBlend, t);
            ApplyBlend(currentBlend);
            yield return null;
        }

        currentBlend = targetBlend;
        ApplyBlend(currentBlend);

        highlightCoroutine = null;
    }

    private void ApplyBlend(float blend)
    {
        // blend 0 = intensidad original, blend 1 = intensidad * multiplier.
        pieceLight.intensity = Mathf.Lerp(originalLightIntensity, originalLightIntensity * lightIntensityMultiplier, blend);

        // Si se configuró un tinte de color (alpha > 0), lo mezclamos también.
        if (lightHighlightColorTint.a > 0f)
        {
            pieceLight.color = Color.Lerp(originalLightColor, lightHighlightColorTint, blend * lightHighlightColorTint.a);
        }
    }

    /// <summary>
    /// Texto que se muestra en el tooltip al hacer raycast sobre la pieza.
    /// Las subclases lo sobreescriben para agregar su información específica,
    /// pero siempre pueden reusar el formato base con base.GetTooltip().
    /// </summary>
    public virtual string GetTooltip()
    {
        return $"<b>{sculptureName}</b>\n{baseTooltip}";
    }
}