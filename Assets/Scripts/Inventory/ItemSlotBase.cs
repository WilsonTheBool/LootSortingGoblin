using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.Inventory
{
    public abstract class ItemSlotBase : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {

        [HideInInspector]
        public Equipment Equipment;

        public UnityEngine.Events.UnityEvent<ItemSlotBase> onSelected;
        public UnityEngine.Events.UnityEvent<ItemSlotBase> onDeselected;


        public GameObject selectObj;

        private void Start()
        {
            SlotSelectionController.instance.AddSelectable(this);
        }

        private void OnDestroy()
        {
            SlotSelectionController.instance.RemoveSelectable(this);
        }

        public abstract ItemPointerController.PointerPickUpStartegy GetPointerStategy_OnPickUp(ItemPointerController controller);
        public abstract ItemPointerController.PointerPutDownStartegy GetPointerStategy_OnPutDown(ItemPointerController controller);


        public abstract bool CanQuickTransfer(ItemPointerController controller);
        

        public abstract ItemSlotBase FindQuickTransferSlot();

        public abstract void SetUITransparent(bool isTransparent);
        public abstract void SetUIUnavailableRed(bool isUnavailable);

        public abstract void UpdateUI();

        public virtual void AddEquipment(Equipment equipment)
        {
            Equipment = equipment;
            UpdateUI();
        }

        public virtual void RemoveEquipment(Equipment equipment)
        {
            if(Equipment == equipment)
            {
                Equipment = null;
                UpdateUI();
            }
        }

        public virtual void OnTransfer(bool isFrom, Equipment equipment)
        {
            
        }

        public virtual void OnPickUp()
        {
            SetUITransparent(true);
        }

        public virtual void OnCancel()
        {
            SetUITransparent(false);
        }

        protected virtual void OnSelect()
        {
            if (selectObj != null) selectObj.gameObject.SetActive(true);
        }

        protected virtual void OnDeselect()
        {
            if (selectObj != null) selectObj.gameObject.SetActive(false);
        }

        public bool IsEmpty()
        {
            return Equipment == null;
        }


        void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
        {
            OnSelect();
            onSelected.Invoke(this);
        }

        void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
        {
            OnDeselect();
            onDeselected.Invoke(this);
        }

    }
}