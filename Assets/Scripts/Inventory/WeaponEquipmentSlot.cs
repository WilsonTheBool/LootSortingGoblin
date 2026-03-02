using Mono.Cecil;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Inventory
{
    public class WeaponEquipmentSlot : ActorEquipmentSlot
    {

        //custom behaviour for 2 handed weapons

        //Need to tie together 2* slots disegnated for weapons

        //Set in editor manualy
        [SerializeField]private WeaponEquipmentSlot[] weaponSlots;

        public override void RemoveEquipment(Equipment equipment)
        {
            if(equipment == null || this.Equipment==null) return;

            if (equipment.placementType == Equipment.EquipmentPlacementType.Weapon_Both)
            {
                //Custom behaviour
                foreach (var slot in weaponSlots)
                {
                    slot.RemoveBaseEquipment(equipment);
                }
            }
            else
            {
                base.RemoveEquipment(equipment);
            }
        }

        

        public override ItemPointerController.PointerPutDownStartegy GetPointerStategy_OnPutDown(ItemPointerController controller)
        {
            if(controller.item.placementType == Equipment.EquipmentPlacementType.Weapon_Both)
            {
                if (controller.item != null && HasPlacement(controller.item.placementType))
                {
                    foreach (var slot in weaponSlots)
                    {
                        if (slot.Equipment != null)
                        {
                            return ItemPointerController.PointerPutDownStartegy.Swap;
                        }
                    }

                    return ItemPointerController.PointerPutDownStartegy.Transfer;

                }

                return ItemPointerController.PointerPutDownStartegy.Cancel;
            }
            else
            {
                return base.GetPointerStategy_OnPutDown(controller);
            }
        }

        public override void AddEquipment(Equipment equipment)
        {

            if(equipment.placementType == Equipment.EquipmentPlacementType.Weapon_Both)
            {
                //Custom behaviour
                foreach(var slot in weaponSlots)
                {
                    slot.AddBaseEquipment(equipment);
                }
            }
            else
            {
                base.AddEquipment(equipment);
            }
                
        }

        private void RemoveBaseEquipment(Equipment equipment)
        {
            base.RemoveEquipment(equipment);
        }

        private void AddBaseEquipment(Equipment equipment)
        {
            base.AddEquipment(equipment);
        }
    }
}