using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static Assets.Scripts.Equipment;


namespace Assets.Scripts
{
    public class BattleActor : MonoBehaviour
    {
        public List<EquipmentSubType> proficiencies;

        public List<Equipment> equipments;

        public bool isAlly;

        public GameObject EquipmentUIWindow_Prefab;

        public UnityEngine.Events.UnityEvent ItemChanged = new UnityEngine.Events.UnityEvent();

        public int GetArmorSum()
        {
            int armor =0;
            foreach (Equipment equip in equipments)
            {
                armor += equip.BaseArmor;
            }

            return armor;
        }
        //public List<DamageData> GetAllBaseDamage(BattleEventArgs args)
        //{
        //    List<DamageData> baseDamages = new List<DamageData>();

        //    foreach (Equipment equip in equipments)
        //    {
        //        baseDamages.AddRange(equip.GetDamageWithPersonalEffects(new EquipmentEventArgs(equip, this, args.battleData)));
        //    }

            
        //    return baseDamages;
        //}

        //public void ApplyImutitiesToDamages(List<DamageData> enemyDamages, BattleEventArgs battleArgs)
        //{
        //    foreach (Equipment e in equipments)
        //    {
        //        e.ApplyImunities(enemyDamages, battleArgs);
        //    }
        //}

        //public void ApplyWeaknessesToDamages(List<DamageData> enemyDamages, BattleEventArgs battleArgs)
        //{
        //    foreach(Equipment e in equipments)
        //    {
        //        e.ApplyWeakness(enemyDamages, battleArgs);
        //    }
        //}

        private void Start()
        {
            foreach (var equip in equipments)
            {
                equip.OnEquip(new EquipmentEventArgs(equip, this, null));
            }
        }

        public void AddEquipment(Equipment equip)
        {
            if (CanEquip(equip))
            {
                equipments.Add(equip);
                equip.OnEquip(new EquipmentEventArgs(equip, this, null));

                ItemChanged.Invoke();
            }
        }

        public void AddEquipmentUnique(Equipment equip)
        {
            if (CanEquip(equip) && !equipments.Contains(equip))
            {
                equipments.Add(equip);
                equip.OnEquip(new EquipmentEventArgs(equip, this, null));

                ItemChanged.Invoke();
            }
        }

        public void RemoveEquiment(Equipment equip)
        {
            if (equipments.Contains(equip))
            {
                equipments.Remove(equip);
                equip.OnUnequip(new EquipmentEventArgs(equip, this, null));

                ItemChanged.Invoke();
            }
        }

        public bool CanEquip(Equipment equip)
        {
            return proficiencies.Contains(equip.subType) && !IsPlacementOccupied(equip.placementType);
        }

        public bool CanUseType(Equipment equip)
        {
            return proficiencies.Contains(equip.subType);
        }

        public bool IsPlacementOccupied(EquipmentPlacementType placement)
        {
            foreach (Equipment equip in equipments)
            {
                if (equip.placementType == placement)
                {
                    return true;
                }

            }

            return false;
        }

        public Equipment GetEquipmentFromPlacement(EquipmentPlacementType placement, out int index)
        {
            index = 1;
            for(int i = 0; i < equipments.Count; i++)
            {
                if (equipments[i].placementType == placement)
                {
                    index = i;
                    return equipments[i];
                }
            }

            return null;
        }
    }
}