using Assets.Scripts.Inventory;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.ItemHeap
{
    public class ItemHeapOptionsUIController : MonoBehaviour
    {
        [SerializeField]
        PlayerInventoryController PlayerInventoryController;

        [SerializeField]
        ItemHeapController ItemHeapController;

        [SerializeField]
        ItemHEapOptionsUIElement element_prefab;

        [SerializeField]
        TMPro.TMP_Text heapPointsCounter;

        [SerializeField]
        Transform elemetnsHolder;

        List<ItemHEapOptionsUIElement> elements = new List<ItemHEapOptionsUIElement>();

        public void StartNewSelection()
        {
            if (ItemHeapController.GetNextOptions())
            {
                AddElements(ItemHeapController.curentOptions);
            }

            heapPointsCounter.text = ItemHeapController.data.currentPoints.ToString() + " pts.";
        }

        public void ItemClicked(Equipment equipment)
        {
            PlayerInventoryController.AddEquipment(equipment);

            RemoveAllElements();

            ItemHeapController.OnItemPicked(equipment);

            if (!ItemHeapController.selectionEnd)
            {
                AddElements(ItemHeapController.curentOptions);
            }
            else
            {
                OnSelectionEnd();
            }

            heapPointsCounter.text = ItemHeapController.data.currentPoints.ToString() + " pts.";
        }

        public void OnSelectionEnd()
        {
            this.gameObject.SetActive(false);
        }

        public void RemoveAllElements()
        {
            foreach(ItemHEapOptionsUIElement element in elements)
            {
                Destroy(element.gameObject);
            }

            elements.Clear();
        }

        public void AddElements(List<Equipment> equipments)
        {
            if(equipments.Count == 0)
            {
                OnSelectionEnd();
            }

            foreach (var equipment in equipments)
            {
                equipment.itemArgs = new ItemEventArgs.ItemSelfArgsData(equipment);
                
                var el = Instantiate(element_prefab, elemetnsHolder);
                el.SetUp(this, equipment);
                elements.Add(el);
            }
        }

        
    }
}