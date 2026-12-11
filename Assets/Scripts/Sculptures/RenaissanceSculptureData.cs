using UnityEngine;

[CreateAssetMenu(fileName = "NewRenaissanceSculpture", menuName = "Museo/Sculpture Data/Renaissance")]
public class RenaissanceSculptureData : SculptureData
{
    [Header("Datos del Renacimiento")]
    [SerializeField] private string artist;
    [SerializeField] private string yearOrPeriod;

    [SerializeField, TextArea(2, 4)]
    private string canonNote; // qué ilustra sobre la racionalización del canon (Gombrich)

    public override string GetTooltip()
    {
        return $"{base.GetTooltip()}\n<i>{artist}, {yearOrPeriod}</i>\n{canonNote}";
    }
}