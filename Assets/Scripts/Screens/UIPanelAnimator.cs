using System.Collections;
using UnityEngine;

/// <summary>
/// Componente reusable para que cualquier panel de UI entre/salga con una
/// transición de escala + fade en vez de aparecer/desaparecer de golpe con
/// SetActive. Pensado para agregarse a cualquier panel existente (pausa,
/// instrucciones, curatorial, tooltip, bitácora) sin duplicar esta lógica
/// en cada manager — y es un buen candidato a Prefab en sí mismo si querés
/// reusar la misma base de panel en varios lugares.
///
/// Uso: en vez de panel.SetActive(true) / panel.SetActive(false), llamá a
/// panel.GetComponent&lt;UIPanelAnimator&gt;().Show() / .Hide().
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class UIPanelAnimator : MonoBehaviour
{
    [SerializeField] private float duration = 0.18f;
    [Tooltip("Escala desde la que 'crece' el panel al aparecer. 1 = sin efecto de escala, solo fade.")]
    [SerializeField] private float startScale = 0.92f;

    private CanvasGroup canvasGroup;
    private RectTransform rect;
    private Coroutine running;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        rect = GetComponent<RectTransform>();
    }

    public void Show()
    {
        gameObject.SetActive(true);
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Animate(show: true));
    }

    public void Hide()
    {
        if (!gameObject.activeSelf) return;
        if (running != null) StopCoroutine(running);
        running = StartCoroutine(Animate(show: false));
    }

    private IEnumerator Animate(bool show)
    {
        float from = show ? 0f : 1f;
        float to = show ? 1f : 0f;
        float elapsed = 0f;

        ApplyBlend(from);

        while (elapsed < duration)
        {
            // unscaledDeltaTime: así la animación no se congela en paneles que
            // ponen Time.timeScale = 0 (Pausa, Diario) apenas se muestran.
            elapsed += Time.unscaledDeltaTime;
            float t = duration > 0f ? elapsed / duration : 1f;
            ApplyBlend(Mathf.Lerp(from, to, t));
            yield return null;
        }

        ApplyBlend(to);

        if (!show) gameObject.SetActive(false);
        running = null;
    }

    private void ApplyBlend(float blend)
    {
        canvasGroup.alpha = blend;
        rect.localScale = Vector3.one * Mathf.Lerp(startScale, 1f, blend);
    }
}