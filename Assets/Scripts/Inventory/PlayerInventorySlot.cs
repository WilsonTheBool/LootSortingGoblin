using System.Collections;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.Inventory
{
    public class PlayerInventorySlot : ItemSlotBase
    {
        public ActorEquipmentWindow actorEquipmentWindow;
        public PlayerInventoryWindow playerInventoryWindow;

        public CanvasGroup CanvasGroup;
        public Image icon;
        public TMPro.TMP_Text itemNameText;
        public GameObject redErrorOverlay;

        public bool CanEquip;

        //public override void OnTransfer(bool isFrom, Equipment equipment)
        //{
        //    if (!isFrom)
        //    {
        //        playerInventoryWindow.AddToInventory(equipment);
        //    }
        //    else
        //    {
        //        playerInventoryWindow.RemoveFromInventory(this);
        //    }
                
        //}

        public override bool CanQuickTransfer(ItemPointerController controller)
        {
            if (!CanEquip) return false;

            foreach(var slot in actorEquipmentWindow.slots)
            {
                if(slot != null && slot.HasPlacement(Equipment.placementType))
                {
                    return true;
                }
            }

            return false;
        }

        public override ItemSlotBase FindQuickTransferSlot()
        {
            foreach (var slot in actorEquipmentWindow.slots)
            {
                if (slot != null && slot.HasPlacement(Equipment.placementType))
                {
                    return slot;
                }
            }

            return null;
        }

        public override ItemPointerController.PointerPickUpStartegy GetPointerStategy_OnPickUp(ItemPointerController controller)
        {
            if(!CanEquip) return ItemPointerController.PointerPickUpStartegy.None;

            if (Equipment != null) return ItemPointerController.PointerPickUpStartegy.PickUp;

            else
            {
                return ItemPointerController.PointerPickUpStartegy.None;
            }
        }

        public override ItemPointerController.PointerPutDownStartegy GetPointerStategy_OnPutDown(ItemPointerController controller)
        {
            if(controller.item != null)
                return ItemPointerController.PointerPutDownStartegy.Transfer;
            else
                return ItemPointerController.PointerPutDownStartegy.Cancel;
        }

        public override void SetUITransparent(bool isTransparent)
        {
            if (isTransparent)
                CanvasGroup.alpha = 0.5f;
            else
                CanvasGroup.alpha = 1f;
        }

        public override void SetUIUnavailableRed(bool isUnavailable)
        {

            redErrorOverlay.SetActive(isUnavailable);
        }

        public override void UpdateUI()
        {
            if (Equipment == null) return;

            icon.sprite = Equipment.baseIcon;
            itemNameText.text = Equipment.GetNameString();

            redErrorOverlay.SetActive(!CanEquip);

        }

        public override void AddEquipment(Equipment equipment)
        {
            playerInventoryWindow.AddToInventory(equipment);

            //base.AddEquipment(equipment);
        }

        public override void RemoveEquipment(Equipment equipment)
        {
            
            StartCoroutine(ScheduleDeletion());
        }

        protected override void OnDeselect()
        {
            base.OnDeselect();
        }

        public void InitialSetUp(Equipment equipment, ActorEquipmentWindow actorWindow, PlayerInventoryWindow playerInventoryWindow)
        {
            this.Equipment = equipment;
            this.actorEquipmentWindow = actorWindow;
            this.playerInventoryWindow = playerInventoryWindow;
            
            if(Equipment != null)
            {
                CanEquip = actorEquipmentWindow.actor.CanUseType(equipment);
            }

            SetUIUnavailableRed(false);
            UpdateUI();
        }

        private IEnumerator ScheduleDeletion()
        {
            yield return new WaitForEndOfFrame();

            playerInventoryWindow.RemoveFromInventory(this);
        }
    }
}