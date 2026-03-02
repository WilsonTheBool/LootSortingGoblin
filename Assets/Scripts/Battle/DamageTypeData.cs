using UnityEngine;

[CreateAssetMenu(fileName = "DamageTypeData", menuName = "Scriptable Objects/DamageTypeData")]
public class DamageTypeData : ScriptableObject
{
    public string typeName;

    public DamageType damageType;

    public Sprite icon;

    public Color textColor;

    public int iconSpriteIndex;

    public enum DamageType
    {
        Physical,
        Magical,
        Bleed,
        Poison,
        Holy,
        Fire,
        Ice,
        Defence,
    }
}
