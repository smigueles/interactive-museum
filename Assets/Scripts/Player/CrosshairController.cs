using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CrosshairController : MonoBehaviour
{
    public static CrosshairController Instance { get; private set; }

    [Header("Referencia a la Image del crosshair (el punto/cruz)")]
    public Image crosshairImage;

    [Header("Colores")]
    public Color idleColor = Color.white;
    public Color activeColor = new Color(1f, 0.85f, 0.4f);

    [Header("Tamaño (opcional: crece un poco cuando hay algo interactuable)")]
    public bool growWhenActive = true;
    public float idleScale = 1f;
    public float activeScale = 1.4f;

    [Header("Texto de ayuda (opcional, aparece junto al crosshair)")]
    public TextMeshProUGUI hintText;
    public string hintMessage = "F: Inspeccionar   ·   E: Registrar";

    private RectTransform rect;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("Ya existe un CrosshairController en la escena. Destruyendo el duplicado.");
            Destroy(this.gameObject);
            return;
        }
        Instance = this;

        if (crosshairImage != null)
        {
            rect = crosshairImage.rectTransform;
            crosshairImage.color = idleColor;
        }
        else
        {
            Debug.LogWarning("CrosshairController: no asignaste 'Crosshair Image' en el Inspector. No va a hacer nada.");
        }

        if (hintText != null)
        {
            hintText.text = hintMessage;
            hintText.gameObject.SetActive(false);
        }
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void SetActive(bool isLookingAtInteractable)
    {
        if (crosshairImage == null) return;

        crosshairImage.color = isLookingAtInteractable ? activeColor : idleColor;

        if (growWhenActive && rect != null)
        {
            float scale = isLookingAtInteractable ? activeScale : idleScale;
            rect.localScale = new Vector3(scale, scale, 1f);
        }

        if (hintText != null) hintText.gameObject.SetActive(isLookingAtInteractable);
    }

    public void SetHintVisible(bool visible)
    {
        if (hintText != null) hintText.gameObject.SetActive(visible);
    }

    /// <summary>
    /// Oculta/muestra el crosshair COMPLETO (incluido el hint), independientemente
    /// de si hay algo interactuable. Lo usa PlayerInteraction mientras el tooltip
    /// está abierto, para que no se superponga con el texto.
    /// </summary>
    public void SetVisible(bool visible)
    {
        if (crosshairImage != null) crosshairImage.enabled = visible;
        if (!visible && hintText != null) hintText.gameObject.SetActive(false);
    }
}