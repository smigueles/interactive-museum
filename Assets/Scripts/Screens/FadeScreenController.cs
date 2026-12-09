using System;
using System.Collections;
using UnityEngine;

public class FadeScreenController : MonoBehaviour
{
    public static FadeScreenController Instance { get; private set; }

    [Header("Referencia al CanvasGroup de la imagen negra fullscreen")]
    public CanvasGroup fadeCanvasGroup;

    [Header("Duración del fade (segundos)")]
    public float fadeDuration = 0.4f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (fadeCanvasGroup != null)
        {
            fadeCanvasGroup.alpha = 0f;
            fadeCanvasGroup.blocksRaycasts = false;
        }
    }

    public void FadeAndExecute(Action duringBlackScreen)
    {
        StartCoroutine(FadeRoutine(() =>
        {
            duringBlackScreen?.Invoke();
            return null;
        }));
    }

    public void FadeAndExecute(Func<IEnumerator> duringBlackScreen)
    {
        StartCoroutine(FadeRoutine(duringBlackScreen));
    }

    private IEnumerator FadeRoutine(Func<IEnumerator> duringBlackScreen)
    {
        yield return StartCoroutine(Fade(0f, 1f));

        if (duringBlackScreen != null)
        {
            IEnumerator routine = duringBlackScreen();
            if (routine != null)
                yield return StartCoroutine(routine);
        }

        yield return new WaitForSeconds(0.1f);
        yield return StartCoroutine(Fade(1f, 0f));
    }

    /// <summary>
    /// Pone la pantalla en negro de una, sin animación, y oculta el crosshair.
    /// Para usar antes de que se vea cualquier frame de una escena recién cargada.
    /// </summary>
    public void SetBlackInstant()
    {
        if (fadeCanvasGroup == null) return;
        fadeCanvasGroup.alpha = 1f;
        fadeCanvasGroup.blocksRaycasts = true;

        if (CrosshairController.Instance != null)
            CrosshairController.Instance.SetVisible(false);
    }

    /// <summary>
    /// Fade desde negro hacia transparente, mostrando el crosshair al terminar.
    /// </summary>
    public void FadeIn()
    {
        StartCoroutine(Fade(1f, 0f));
    }

    private IEnumerator Fade(float from, float to)
    {
        if (fadeCanvasGroup == null) yield break;

        // Si vamos HACIA negro (to >= 1), ocultamos el crosshair de entrada.
        if (to >= 1f && CrosshairController.Instance != null)
            CrosshairController.Instance.SetVisible(false);

        fadeCanvasGroup.blocksRaycasts = true;
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            fadeCanvasGroup.alpha = Mathf.Lerp(from, to, elapsed / fadeDuration);
            yield return null;
        }

        fadeCanvasGroup.alpha = to;
        fadeCanvasGroup.blocksRaycasts = (to >= 1f);

        // Si llegamos a transparente del todo (to <= 0), mostramos el crosshair de nuevo.
        if (to <= 0f && CrosshairController.Instance != null)
            CrosshairController.Instance.SetVisible(true);
    }
}