using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Assets.Scripts.UI;

namespace Assets.Scripts.ItemHeap
{
    [RequireComponent(typeof(ItemInfoObject))]
    public class ItemHEapOptionsUIElement : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public Image selectObject;

        public ItemHeapOptionsUIController controller;

        public ItemInfoObject itemInfoObject;

        public Equipment Equipment;

     
        bool isSelected;

        public void SetUp(ItemHeapOptionsUIController controller, Equipment equipment)
        {
            this.controller = controller;
            this.Equipment = equipment;

            selectObject.gameObject.SetActive(false);
            itemInfoObject.SetUp(new ItemEventArgs.ItemSelfArgsData(Equipment), null);
            UpdateUI();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            controller.ItemClicked(this.Equipment);
            //OnPointerExit(eventData);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            isSelected = true;

            //infoText.gameObject.SetActive(isSelected);

            //infoText.Clear();

            //Equipment.SetInfoText(infoText, subInfo);

            selectObject.gameObject.SetActive(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            //if (isSelected)
            //{
            //    isSelected = false;

            //    infoText.gameObject.SetActive(isSelected);
            //}
            isSelected=false;
            selectObject.gameObject.SetActive(false);
        }

        private void UpdateUI()
        {

            itemInfoObject.UpdateUI(new ItemEventArgs.ItemSelfArgsData(Equipment), null);
        }
    }
}
