using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Inventory
{
    public  class PlayerInventoryWindow: MonoBehaviour
    {
        public PlayerInventoryController PlayerInventoryController;

        public List<PlayerInventorySlot> slots;

        public PlayerInventorySlot prefab;

        public EquipmentSelection curentSelect;
        public EquipmentSortingMethod curentSort;

        public Transform SlotsHodler;

        public ActorEquipmentWindow ActorEquipmentWindow;

        public InventoryBG  InventoryBG;

        private void Start()
        {
            SetUp();
        }

        public void SetUp()
        {
            foreach(var item in PlayerInventoryController.equipments)
            {
                CreateUIInventory(item);
            }
        }

        public PlayerInventorySlot AddToInventory(Equipment equipment)
        {
            var slot = Instantiate(prefab, SlotsHodler);

            PlayerInventoryController.AddEquipment(equipment);

            slot.InitialSetUp(equipment, ActorEquipmentWindow, this);
            slots.Add(slot);

            slot.transform.SetAsFirstSibling();

            if (!IsSlotInSelection(slot))
            {
                slot.gameObject.SetActive(false);
            }

            return slot;

        }

        private void CreateUIInventory(Equipment equipment)
        {
            var slot = Instantiate(prefab, SlotsHodler);

            slot.InitialSetUp(equipment, ActorEquipmentWindow, this);
            slots.Add(slot);

            slot.transform.SetAsFirstSibling();

            if (!IsSlotInSelection(slot))
            {
                slot.gameObject.SetActive(false);
            }
        }

        public void RemoveFromInventory(Equipment equipment)
        {
            PlayerInventoryController.RemoveEquipment(equipment);

            PlayerInventorySlot found = null;

            foreach(var slot in slots)
            {
                if(slot.Equipment == equipment)
                {
                    found = slot;
                }
            }

            if(found != null)
            {
                slots.Remove(found);
                Destroy(found.gameObject);
            }
        }

        public void RemoveFromInventory(PlayerInventorySlot slotToRemove)
        {

            PlayerInventoryController.RemoveEquipment(slotToRemove.Equipment);
            if (slotToRemove != null)
            {
                slots.Remove(slotToRemove);
                Destroy(slotToRemove.gameObject);
            }
        }

        CompareEquipmentByName compareEquipmentByName = new CompareEquipmentByName();
        CompareEquipmentByType compareEquipmentByType = new CompareEquipmentByType();
        CompareEquipmentByTier compareEquipmentByTier = new CompareEquipmentByTier();

        public void SortInventory(EquipmentSortingMethod method)
        {
            curentSort = method;

            if (method == EquipmentSortingMethod.None) return;
            else
            if (method == EquipmentSortingMethod.ByName)
            {
                slots.Sort(compareEquipmentByName);
            }
            else
            if (method == EquipmentSortingMethod.ByType)
            {
                slots.Sort(compareEquipmentByType);
            }
            else
            if (method == EquipmentSortingMethod.ByTier)
            {
                slots.Sort(compareEquipmentByTier);
            }

            for (int i = 0; i < slots.Count; i++)
            {
                slots[i].transform.SetSiblingIndex(i);
            }
        }

        public void SortInventory(int methodIndex)
        {
            SortInventory((EquipmentSortingMethod)methodIndex);
        }

        public void ChangeSelection(int selectionIndex)
        {
            ChangeSelection((EquipmentSelection)selectionIndex);
        }

        public void ChangeSelection(EquipmentSelection selection)
        {
            curentSelect = selection;

            foreach(var slot in slots)
            {
                slot.gameObject.SetActive(IsSlotInSelection(slot));
            }
        }

        public enum EquipmentSelection
        {
            All,
            Weapons,
            Armor,
            Acccessories,
        }

        private bool IsSlotInSelection(PlayerInventorySlot slot)
        {
            switch (curentSelect)
            {
                case EquipmentSelection.All: return true;

                    case EquipmentSelection.Weapons:
                    {
                        return slot.Equipment.placementType == Equipment.EquipmentPlacementType.Weapon_MainHand ||
                             slot.Equipment.placementType == Equipment.EquipmentPlacementType.Weapon_OtherHand ||
                              slot.Equipment.placementType == Equipment.EquipmentPlacementType.Weapon_Both;
                    }
                    case EquipmentSelection.Armor:
                    {
                        return slot.Equipment.subType == Equipment.EquipmentSubType.Armor;
                    }
                    case EquipmentSelection.Acccessories:
                    {
                        return slot.Equipment.placementType == Equipment.EquipmentPlacementType.Accessory;
                    }
            }

            return false;
        }

        public enum EquipmentSortingMethod
        {
            None,
            ByName,
            ByType,
            ByTier,
        }

        public class CompareEquipmentByName : IComparer<PlayerInventorySlot>
        {
            public int Compare(PlayerInventorySlot x, PlayerInventorySlot y)
            {
                return x.Equipment.displayName.CompareTo(y.Equipment.displayName);
            }
        }

        public class CompareEquipmentByType : IComparer<PlayerInventorySlot>
        {
            public int Compare(PlayerInventorySlot x, PlayerInventorySlot y)
            {
                if(x.Equipment.subType == Equipment.EquipmentSubType.Armor && y.Equipment.subType == Equipment.EquipmentSubType.Armor)
                {
                    return x.Equipment.placementType.CompareTo(y.Equipment.placementType);
                }
                else
                {
                    return x.Equipment.subType.CompareTo(y.Equipment.subType);
                }
            }
        }

        public class CompareEquipmentByTier : IComparer<PlayerInventorySlot>
        {
            public int Compare(PlayerInventorySlot x, PlayerInventorySlot y)
            {
                return x.Equipment.tier.CompareTo(y.Equipment.tier);
            }
        }
    }
}
