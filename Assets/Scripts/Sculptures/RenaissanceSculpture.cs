using UnityEngine;

public class RenaissanceSculpture : Sculpture
{
    [Header("Datos (Scriptable Object)")]
    [SerializeField] private RenaissanceSculptureData data;

    public override string GetTooltip()
    {
        return data != null ? data.GetTooltip() : base.GetTooltip();
    }
}