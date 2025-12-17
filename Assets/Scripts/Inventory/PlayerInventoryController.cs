using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Inventory
{
    public class PlayerInventoryController : MonoBehaviour
    {

        public List<Equipment> equipments = new List<Equipment>();

        public void AddEquipment(Equipment equip)
        {
            equipments.Add(equip);
        }

        public void RemoveEquipment(Equipment equip)
        {
            equipments.Remove(equip);
        }
    }
}