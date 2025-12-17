using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Assets.Scripts.Inventory
{
    public class ItemPointerController : MonoBehaviour
    {
        [SerializeField]
        InputActionReference click;

        [SerializeField]
        InputActionReference shift;

        [SerializeField]
        SlotSelectionController slotSelectionController;

        [SerializeField]
        ActorEquipmentWindow equipmentWindow;

        [SerializeField]
        ItemPointerObject pointerObject;

        public bool isHoldingItem;

        public Equipment item;

        public ItemSlotBase source;

        bool isShiftHold;

        private void Awake()
        {

            click.action.performed += Click_Start;
            click.action.canceled += Click_End;

            shift.action.performed += Shift_Down;
            shift.action.canceled += Shift_Up; 
        }

        private void Shift_Up(InputAction.CallbackContext obj)
        {
            isShiftHold = false;
        }

        private void Shift_Down(InputAction.CallbackContext obj)
        {
            isShiftHold = true;
        }

        private void Click_End(InputAction.CallbackContext obj)
        {
            if (slotSelectionController != null && slotSelectionController.selected != null)
            {
                var strategy = slotSelectionController.selected.GetPointerStategy_OnPutDown(this);

                TryPutDown(strategy);
            }
            else
            {
                TryPutDown(PointerPutDownStartegy.Cancel);
            }
        }

        private void Click_Start(InputAction.CallbackContext obj)
        {
            if (!isShiftHold)
            {
                if (slotSelectionController != null && slotSelectionController.selected != null)
                {
                    var strategy = slotSelectionController.selected.GetPointerStategy_OnPickUp(this);

                    TryPickUp(strategy);
                }
            }
            else
            {
                if (slotSelectionController != null && slotSelectionController.selected != null)
                {
                    if (slotSelectionController.selected.CanQuickTransfer(this))
                    {
                        var slot = slotSelectionController.selected.FindQuickTransferSlot();

                        if(slot != null)
                            FastTransfer(slot);
                    }
                    
                }
            }
            
        }

        private void Start()
        {
            if(slotSelectionController == null)
            {
                slotSelectionController = SlotSelectionController.instance;
            }
        }
        public enum PointerPutDownStartegy
        {
            Cancel,
            Swap,
            Transfer,
            Delete,

        }

        public enum PointerPickUpStartegy
        {
            None,
            PickUp,
        }

        private void OnTryPickUp()
        {
            if (slotSelectionController.selected != null)
            {
                source = slotSelectionController.selected;
                item = source.Equipment;
                pointerObject.SetIcon(item.baseIcon);
                isHoldingItem = true;
                source.OnPickUp();
                source.SetUITransparent(true);

                equipmentWindow.ShowUnavailableSlots(item);
            }
        }

        private void OnTryCancel()
        {
            if (item == null) return;

            pointerObject.SetIcon(null);
            source.SetUITransparent(false);

            item = null;
            source.OnCancel();
            source=null;
            isHoldingItem = false;

            equipmentWindow.ShowUnavailableSlots(null);
        }

        private void FastTransfer(ItemSlotBase slot)
        {
            if (slot.Equipment != null)
            {
                //Swap
                var newOwner = slot;
                source = slotSelectionController.selected;
                item = source.Equipment;

                Equipment equipment = newOwner.Equipment;

                source.OnTransfer(true, item);
                newOwner.OnTransfer(true, equipment);

                newOwner.OnTransfer(false, item);
                source.OnTransfer(false, equipment);


                item = null;

                source = null;
            }
            else
            {
                //Transfer
                var newOwner = slot;
                source = slotSelectionController.selected;
                item = source.Equipment;
                source.OnTransfer(true, item);
                newOwner.OnTransfer(false, item);

                item = null;

                source = null;
            }

        }

        private void OnTryTransfer()
        {
            pointerObject.SetIcon(null);
            source.SetUITransparent(false);

            var newOwner = slotSelectionController.selected;

            source.OnTransfer(true, item);
            newOwner.OnTransfer(false, item);

            item = null;
            
            source = null;
            isHoldingItem = false;

            equipmentWindow.ShowUnavailableSlots(null);
        }

        private void OnTrySwap()
        {
            pointerObject.SetIcon(null);
            source.SetUITransparent(false);

            var newOwner = slotSelectionController.selected;

            Equipment equipment = newOwner.Equipment;

            source.OnTransfer(true, item);
            newOwner.OnTransfer(true, equipment);

            newOwner.OnTransfer(false, item);
            source.OnTransfer(false, equipment);

            item = null;

            source = null;
            isHoldingItem = false;

            equipmentWindow.ShowUnavailableSlots(null);
        }

        public void TryPutDown(PointerPutDownStartegy startegy)
        {
            switch (startegy)
            {
                case PointerPutDownStartegy.Cancel:
                    {
                        OnTryCancel();
                        
                        return;
                    }
                case PointerPutDownStartegy.Transfer:
                    {
                        OnTryTransfer();
                        return;
                    }
                case PointerPutDownStartegy.Swap:
                    {
                        OnTrySwap();
                        return;
                    }
                default:
                    {
                        OnTryCancel();
                        return;
                    }
            }
        }

        public void TryPickUp(PointerPickUpStartegy startegy)
        {
            switch (startegy)
            {
                case PointerPickUpStartegy.None:
                    {
                        return;
                    }
                case PointerPickUpStartegy.PickUp:
                    {
                        OnTryPickUp();
                        return;
                    }
            }
        }
    }
}