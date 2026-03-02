
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEditor.Progress;
using static UnityEngine.GraphicsBuffer;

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
            if (slotSelectionController != null && slotSelectionController.selected != null && item != null)
            {
                var strategy = GetPointerStategy_OnPutDown();

                TryPutDown(strategy);
            }
            else
            {
                TryPutDown(PointerPutDownStartegy.Cancel);
            }
        }

        private PointerPutDownStartegy GetPointerStategy_OnPutDown()
        {


            if(slotSelectionController.selected.CanShareSlots() && item.IsShareItem)
            {
                var targets = GetCurentSelectedSLots(item);

                PointerPutDownStartegy strat = PointerPutDownStartegy.Transfer;

                foreach(var target in targets)
                {
                    var res = target.GetPointerStategy_OnPutDown(this);

                    if(res == PointerPutDownStartegy.Cancel)
                    {
                        strat = PointerPutDownStartegy.Cancel;
                        break;
                    }

                    if(res == PointerPutDownStartegy.Swap)
                    {
                        strat = PointerPutDownStartegy.Swap;
                        break;
                    }
                }

                return strat;
            }
            else
            {
                return slotSelectionController.selected.GetPointerStategy_OnPutDown(this);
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
                        var slot = slotSelectionController.selected;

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

        private List<ItemSlotBase> GetCurentSourceSLots(Equipment sourceItem)
        {


            if (source.CanShareSlots() && ((sourceItem != null && sourceItem.IsShareItem) ||
                (slotSelectionController.selected.Equipment != null && slotSelectionController.selected.Equipment.IsShareItem)))
            {
                var list = GetAllSlotsOfType(sourceItem.placementType, 2);

                List<ItemSlotBase> result = new List<ItemSlotBase>(list);

                return result;
            }
            else
            {
                return new List<ItemSlotBase>() { source };
            }
        }

        private List<ItemSlotBase> GetCurentSelectedSLots(Equipment Item)
        {


            if (slotSelectionController.selected.CanShareSlots() 
                && 
                (Item != null && Item.IsShareItem))
            {


                var list = GetAllSlotsOfType(Item.placementType,  2);

                List<ItemSlotBase> result = new List<ItemSlotBase>(list);

                return result;
            }

            if (slotSelectionController.selected.CanShareSlots() &&        
                (slotSelectionController.selected.Equipment != null && slotSelectionController.selected.Equipment.IsShareItem))
            {


                var list = GetAllSlotsOfType(slotSelectionController.selected.Equipment.placementType, 2);

                List<ItemSlotBase> result = new List<ItemSlotBase>(list);

                return result;
            }


            
                return new List<ItemSlotBase>() { slotSelectionController.selected };
           
        }

        private void FastTransfer(ItemSlotBase slot)
        {
            var target = slot.FindQuickTransferSlot();

            if (target != null && slot.Equipment != null)
            {
                item = slot.Equipment;
                source = slot;
                var savedSelected = slotSelectionController.selected;
                slotSelectionController.selected = target;

                var strategy = GetPointerStategy_OnPutDown();

                TryPutDown(strategy);

                slotSelectionController.selected = savedSelected;

                item = null;
                source = null;
            }

        }

        private void OnTryTransfer()
        {
            pointerObject.SetIcon(null);
            source.SetUITransparent(false);

            List<ItemSlotBase> sourceSlolts = GetCurentSourceSLots(item);
            List<ItemSlotBase> targetSlots = GetCurentSelectedSLots(item);

            Equipment srceEquipment = item;
            foreach (var src in sourceSlolts)
            {
                src.RemoveEquipment(item);
            }

            foreach (var target in targetSlots)
            {
               target.AddEquipment(item);
            }

            item = null;
            
            source = null;
            isHoldingItem = false;

            equipmentWindow.ShowUnavailableSlots(null);
        }

        

        private void OnTrySwap()
        {
            pointerObject.SetIcon(null);
            source.SetUITransparent(false);

            List<ItemSlotBase> sourceSlolts = GetCurentSourceSLots(item);
            List<ItemSlotBase> targetSlots = GetCurentSelectedSLots(item);

            List<Equipment> sourceEquipments = new();
            List<Equipment> targetEquipments = new();

            foreach(var src in sourceSlolts)
            {
                if (src.Equipment != null && !sourceEquipments.Contains(src.Equipment))
                    sourceEquipments.Add(src.Equipment);
                
            }
            foreach (var target in targetSlots )
            {
                if (target.Equipment != null && !targetEquipments.Contains(target.Equipment))
                    targetEquipments.Add(target.Equipment);

            }


            foreach (var src in sourceSlolts)
            {
                if (src.Equipment != null)
                    Debug.Log("Source Removing " + src.Equipment);
                src.RemoveEquipment(src.Equipment);

            }

            Debug.Log("Target Count " + targetSlots.Count);
            foreach (var target in targetSlots)
            {

                if(target.Equipment != null)
                    Debug.Log("Target Removing " + target.Equipment);

                target.RemoveEquipment(target.Equipment);

            }


            foreach (var src in sourceSlolts)
            {
                foreach(var eqip in targetEquipments)
                {
                  
                        src.AddEquipment(eqip);
                }

            }

            if(sourceEquipments.Count == 1 && sourceEquipments[0].IsShareItem)
            {
                foreach(var target in targetSlots)
                {
                    foreach (var eqip in sourceEquipments)
                    {
                        target.AddEquipment(eqip);
                    }
                }

                
            }
            else
            {
                var target = targetSlots[0];

                foreach (var eqip in sourceEquipments)
                {

                    target.AddEquipment(eqip);
                }
            }

               


            item = null;

            source = null;
            isHoldingItem = false;

            equipmentWindow.ShowUnavailableSlots(null);
        }

       

        private ActorEquipmentSlot[] GetAllSlotsOfType(Equipment.EquipmentPlacementType type ,int arrayMaxSize = 99)
        {
            List<ActorEquipmentSlot> slots = new List<ActorEquipmentSlot> ();

            foreach(var slot in slotSelectionController.selectables)
            {
                ActorEquipmentSlot actorSlot = slot as ActorEquipmentSlot;
                if (actorSlot != null && actorSlot.HasPlacement(type))
                {
                    slots.Add(actorSlot);

                    if(slots.Count >= arrayMaxSize)
                    {
                        return slots.ToArray();
                    }
                }
            }

            return slots.ToArray();
        }

        private ActorEquipmentSlot[] GetAllSlotsOfTypes(Equipment.EquipmentPlacementType type1, Equipment.EquipmentPlacementType type2, int arrayMaxSize = 99)
        {
            List<ActorEquipmentSlot> slots = new List<ActorEquipmentSlot>();

            foreach (var slot in slotSelectionController.selectables)
            {
                ActorEquipmentSlot actorSlot = slot as ActorEquipmentSlot;
                if (actorSlot != null && actorSlot.HasPlacement(type1) || actorSlot.HasPlacement(type2))
                {
                    slots.Add(actorSlot);

                    if (slots.Count >= arrayMaxSize)
                    {
                        return slots.ToArray();
                    }
                }
            }

            return slots.ToArray();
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