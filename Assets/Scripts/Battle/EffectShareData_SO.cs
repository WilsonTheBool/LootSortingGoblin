using UnityEditor;
using UnityEngine;

namespace Assets.Scripts
{
    [CreateAssetMenu(fileName = "EffectData_SO", menuName = "ScriptableObjects/EffectData_SO")]
    public class EffectShareData_SO : ScriptableObject
    {
        public bool isDisplayOnItemName;

        public string displayName;

        [SerializeField]
        private Color displayColor;

        [SerializeField]
        private bool GetColorFromDamageType;
        [SerializeField]
        private DamageTypeData typeData;

        public ItemHeap.OwnershipData_SO ownershipData_SO;


        public Color GetColor()
        {
            if(GetColorFromDamageType && typeData != null)
            {
                return typeData.textColor;
            }

            return displayColor;
        }
    }
}