using UnityEngine;

public abstract class SculptureData : ScriptableObject
{
    [Header("Datos generales")]
    [SerializeField] protected string sculptureName;

    [SerializeField, TextArea(2, 5)]
    protected string baseTooltip;

    public string SculptureName => sculptureName;

    public virtual string GetTooltip()
    {
        return $"<b>{sculptureName}</b>\n{baseTooltip}";
    }
}