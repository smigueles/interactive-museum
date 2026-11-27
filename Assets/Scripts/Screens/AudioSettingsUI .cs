using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

/// <summary>
/// Panel de ajuste de volumen (Música / SFX) con sliders, controlando
/// directamente el AudioMixer vía parámetros expuestos.
///
/// Setup previo en el AudioMixer (una sola vez):
/// 1. Seleccioná el grupo "Music" en el Mixer -> click derecho sobre "Volume"
///    en el Inspector -> "Expose 'Volume (of Music)' to script".
/// 2. Arriba a la izquierda del Mixer, pestaña "Exposed Parameters" -> doble click
///    sobre el parámetro recién expuesto -> renombralo exactamente a "MusicVolume".
/// 3. Repetí lo mismo con el grupo "SFX" -> nombralo "SFXVolume".
///
/// Después, armá un panel con dos Sliders (rango 0.0001 a 1, para evitar
/// log10(0) que rompe el cálculo de decibeles) y asignalos acá.
/// </summary>
public class AudioSettingsUI : MonoBehaviour
{
    [SerializeField] private AudioMixer mixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private const string MusicParam = "MusicVolume";
    private const string SfxParam = "SFXVolume";

    private void Start()
    {
        if (musicSlider != null)
        {
            musicSlider.minValue = 0.0001f;
            musicSlider.maxValue = 1f;
            musicSlider.value = 1f;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.minValue = 0.0001f;
            sfxSlider.maxValue = 1f;
            sfxSlider.value = 1f;
            sfxSlider.onValueChanged.AddListener(SetSfxVolume);
        }
    }

    // Conversión lineal (0-1, lo que entiende un Slider) a decibeles
    // (lo que entiende el AudioMixer, con 0dB = volumen normal y valores
    // negativos grandes = casi silencio). log10(0) no existe, por eso el
    // minValue del slider nunca llega a 0 exacto.
    public void SetMusicVolume(float linear)
    {
        mixer.SetFloat(MusicParam, Mathf.Log10(linear) * 20f);
    }

    public void SetSfxVolume(float linear)
    {
        mixer.SetFloat(SfxParam, Mathf.Log10(linear) * 20f);
    }
}