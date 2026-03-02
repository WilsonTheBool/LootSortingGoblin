using Assets.Scripts.UI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Assets.Scripts.Inventory
{
    public class SlotSelectionController : MonoBehaviour
    {

        public static SlotSelectionController instance;

        public List<ItemSlotBase> selectables = new List<ItemSlotBase>();

        public ItemSlotBase selected;

        public static UnityEvent<ItemSlotBase> SelectedChanged = new UnityEvent<ItemSlotBase>();

        public ItemInfoObject itemInfoObject;

      

        private void Awake()
        {
            instance = this;
            itemInfoObject.gameObject.SetActive(false);
        }

        private void OnSelect(ItemSlotBase slot)
        {
            if(slot == null || slot == selected) return;

            selected = slot;

            SelectedChanged.Invoke(selected);

            if (slot.Equipment != null)
            {
                itemInfoObject.gameObject.SetActive(true);
                itemInfoObject.Clear();
                itemInfoObject.SetUp(new ItemEventArgs.ItemSelfArgsData(slot.Equipment), null);
                itemInfoObject.UpdateUI(new ItemEventArgs.ItemSelfArgsData(slot.Equipment), null);
            }
            else
            {
                itemInfoObject.gameObject.SetActive(false);
            }
                
        }

        private void OnDeSelect(ItemSlotBase slot)
        {
            if (slot == null || slot != selected) return;

            selected = null;

            SelectedChanged.Invoke(selected);

            itemInfoObject.gameObject.SetActive(false);
        }


        public void AddSelectable(ItemSlotBase slot)
        {
            if (!selectables.Contains(slot))
            {
                selectables.Add(slot);
                slot.onSelected.AddListener(OnSelect);
                slot.onDeselected.AddListener(OnDeSelect);
            }
        }

        public void RemoveSelectable(ItemSlotBase slot)
        {
            if (selectables.Contains(slot))
            {
                selectables.Remove(slot);

                slot.onSelected.RemoveListener(OnSelect);
                slot.onDeselected.RemoveListener(OnDeSelect);
            }
        }
    }
}