using System;
using System.Collections.Generic;
using UnityEngine;


namespace Assets.Scripts.ItemHeap
{
    internal class ItemHeapController: MonoBehaviour
    {
        [SerializeField] public ItemHeapData data;

        [SerializeField] ItemCreator creator;

        public List<Equipment> curentOptions = new List<Equipment>();

        public bool selectionEnd;

        public bool GetNextOptions()
        {
            if(creator.CreateItemsNewChoice(data, out curentOptions) )
            {
                selectionEnd = false;
                return true;
            }
            else
            {
                selectionEnd = true;
                return false;
            }
        }

        public void OnItemPicked(Equipment equipment)
        {
            data.currentPoints -= equipment.GetFullCost();

            GetNextOptions();
        }
    }
}
