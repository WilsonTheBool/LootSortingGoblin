using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Assets.Scripts.Inventory
{
    public class ActorEquipmentWindow : MonoBehaviour
    {
        public List<ActorEquipmentSlot> slots;

        public GameObject curentWindow;
        public BattleActor actor;

        public PlayerInventoryWindow playerInventoryWindow;

        private void Start()
        {
            SetUp(this.actor);

            foreach(var slot in slots)
            {
                slot.InitialSetUp(null, this, playerInventoryWindow);
               

            }

            foreach(var equip in actor.equipments)
            {
                var slot = FindSlot(equip.placementType);

                if (slot != null)
                {
                    slot.Equipment = equip;
                    slot.UpdateUI();
                }
            }
        }

        public void SetUp(BattleActor actor)
        {
            this.actor = actor;
            CreateNewWindow(actor.EquipmentUIWindow_Prefab);
        }

        public void ShowUnavailableSlots(Equipment equipment)
        {
            if(equipment == null)
            {
                foreach(var slot in slots)
                {
                    slot.SetUIUnavailableRed(false);
                }

            }
            else
            {
                foreach (var slot in slots)
                {
                    slot.SetUIUnavailableRed(slot.placementType != equipment.placementType);
                }
            }
        }

        public ActorEquipmentSlot FindSlot(Equipment.EquipmentPlacementType placement)
        {
            foreach (var slot in slots)
            {
                if(slot.placementType == placement)
                {
                    return slot;
                }
            }

            return null;
        }

        public void CreateNewWindow(GameObject prefab)
        {
            if(curentWindow != null)
            {
                Destroy(curentWindow);
            }

            curentWindow = Instantiate(prefab,this.transform);

            slots = new List<ActorEquipmentSlot>(curentWindow.GetComponentsInChildren<ActorEquipmentSlot>());


        }
    }
}