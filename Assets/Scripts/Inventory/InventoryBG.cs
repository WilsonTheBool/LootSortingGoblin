using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Inventory
{
    public class InventoryBG : ItemSlotBase
    {
        [SerializeField]
        PlayerInventoryWindow Controller;
        public override bool CanQuickTransfer(ItemPointerController controller)
        {
            return false;
        }

        public override ItemSlotBase FindQuickTransferSlot()
        {
            return null;
        }

        public override ItemPointerController.PointerPickUpStartegy GetPointerStategy_OnPickUp(ItemPointerController controller)
        {
            return ItemPointerController.PointerPickUpStartegy.None;
        }

        public override ItemPointerController.PointerPutDownStartegy GetPointerStategy_OnPutDown(ItemPointerController controller)
        {
            if(controller.source is ActorEquipmentSlot)
            {
                return ItemPointerController.PointerPutDownStartegy.Transfer;
            }

            return ItemPointerController.PointerPutDownStartegy.Cancel;
        }

        public override void SetUITransparent(bool isTransparent)
        {
            return;
        }

        public override void SetUIUnavailableRed(bool isUnavailable)
        {
            return;
        }

        public override void AddEquipment(Equipment equipment)
        {
            Controller.AddToInventory(equipment);
        }

        public override void RemoveEquipment(Equipment equipment)
        {
            
        }

        public override void UpdateUI()
        {
            return;
        }
    }
}