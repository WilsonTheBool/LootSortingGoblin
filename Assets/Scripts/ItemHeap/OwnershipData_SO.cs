using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.ItemHeap
{
    [CreateAssetMenu(menuName = "ScriptableObjects/Ownership Data SO")]
    public class OwnershipData_SO : ScriptableObject
    {
        [SerializeField] Equipment.EquipmentSubType[] typesToInclude;

        public bool CanAdd(Equipment equip)
        {
            return ArrayUtility.Contains(typesToInclude, equip.subType);
        }
    }
}