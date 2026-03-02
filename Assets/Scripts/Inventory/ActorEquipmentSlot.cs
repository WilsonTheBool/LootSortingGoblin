using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Inventory
{
    public class ActorEquipmentSlot : ItemSlotBase
    {
        public ActorEquipmentWindow actorEquipmentWindow;
        public PlayerInventoryWindow playerInventoryWindow;

        public Equipment.EquipmentPlacementType[] placementTypes;

        public Image itemIcon;
        public Image emptyIcon;
        public GameObject redOverlay;

        public override bool CanQuickTransfer(ItemPointerController controller)
        {
            return Equipment != null;
        }

        public override ItemSlotBase FindQuickTransferSlot()
        {
            return playerInventoryWindow.InventoryBG;
        }

        public override ItemPointerController.PointerPickUpStartegy GetPointerStategy_OnPickUp(ItemPointerController controller)
        {
            if(Equipment != null)
            {
                return ItemPointerController.PointerPickUpStartegy.PickUp;
            }
            else
            {
                return ItemPointerController.PointerPickUpStartegy.None;
            }
        }

        public bool HasPlacement(Equipment.EquipmentPlacementType type) 
        { 
            foreach(var slot in placementTypes)
            {
                if(slot == type)
                {
                    return true;
                }
            }

            return false;
        }


        public override bool CanShareSlots()
        {
            return HasPlacement(Equipment.EquipmentPlacementType.Weapon_Both);
        }

        public override ItemPointerController.PointerPutDownStartegy GetPointerStategy_OnPutDown(ItemPointerController controller)
        {
            if(controller.item!= null && HasPlacement(controller.item.placementType))
            {
                if(Equipment == null)
                {
                    return ItemPointerController.PointerPutDownStartegy.Transfer;
                }
                else
                {
                    return ItemPointerController.PointerPutDownStartegy.Swap;
                }
            }

            return ItemPointerController.PointerPutDownStartegy.Cancel;
        }

        

        public override void SetUITransparent(bool isTransparent)
        {
            Color color = itemIcon.color;

            if (isTransparent)
            {
                color.a = 0.5f;
            }
            else
            {
                color.a = 1f;
            }

            itemIcon.color = color;
        }

        public override void SetUIUnavailableRed(bool isUnavailable)
        {
            redOverlay.SetActive(isUnavailable);
        }

        public override void UpdateUI()
        {
            if(Equipment == null)
            {
                emptyIcon.gameObject.SetActive(true);
                itemIcon.gameObject.SetActive(false);
                //itemIcon.sprite = emptySprite;
            }
            else
            {
                emptyIcon.gameObject.SetActive(false);
                itemIcon.gameObject.SetActive(true);
                itemIcon.sprite = Equipment.baseIcon;
            }
                
        }
        
        public void InitialSetUp(Equipment equipment, ActorEquipmentWindow actorWindow, PlayerInventoryWindow playerInventoryWindow)
        {
            this.Equipment = equipment;
            this.actorEquipmentWindow = actorWindow;
            this.playerInventoryWindow = playerInventoryWindow;

            UpdateUI();
        }

        public override void RemoveEquipment(Equipment equipment)
        {
            actorEquipmentWindow.actor.RemoveEquiment(equipment);
            base.RemoveEquipment(equipment);
        }

        public override void AddEquipment(Equipment equipment)
        {
            if (!HasPlacement(equipment.placementType)) return;

            if(equipment.placementType == Equipment.EquipmentPlacementType.Weapon_Both)
            {
                actorEquipmentWindow.actor.AddEquipmentUnique(equipment);
            }
            else
            {
                actorEquipmentWindow.actor.AddEquipment(equipment);
            }
                
            base.AddEquipment(equipment);
        }
    }
}