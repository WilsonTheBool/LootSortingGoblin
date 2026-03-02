using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


namespace Assets.Scripts.ItemEventArgs
{
    public class ItemSelfArgsData: IInfoTextProvider
    {
        public Equipment self;

        public List<DamageArgsData> damages;

        public DamageArgsData armor;

        public ItemSelfArgsData(Equipment self)
        {
            this.self = self;
            damages = new List<DamageArgsData>();

            armor = new DamageArgsData(self.BaseArmor, null);

            foreach(var baseDamage in self.baseDamages)
            {
                damages.Add(new DamageArgsData(baseDamage.baseDamage, baseDamage.damageType));
            }

            foreach(var effect in self.equipmentEffects)
            {
                effect.OnItemCollection(this);
            }
        }

        public bool HasType(DamageTypeData damageType)
        {
            foreach (var data in damages)
            {
                if (data.damageType == damageType)
                {
                    
                    return true;
                }

            }

            return false;
        }

        public void AddChanger_Armor(DamageChanger changer, DamageArgsData.ChangerLayerType type)
        {
            armor.AddChanger(changer, type);
        }

        public void AddChanger(DamageChanger changer, DamageArgsData data, DamageArgsData.ChangerLayerType type)
        {
            data.AddChanger(changer, type);
        }

        public void AddChanger(DamageChanger changer, DamageTypeData damageType, DamageArgsData.ChangerLayerType type, bool isSingle = true)
        {
            if (!isSingle)
            {
                bool isFound = false;
                foreach (var data in damages)
                {
                    if (data.damageType == damageType)
                    {
                        data.AddChanger(changer, type);
                        isFound = true;
                    }

                }

                if (!isFound)
                {
                    //If no data of that type add empty
                    var d = new DamageArgsData(0, damageType);
                    damages.Add(d);
                    d.AddChanger(changer, type);
                }
            }
            else
            {
                foreach (var data in damages)
                {
                    if (data.damageType == damageType)
                    {
                        data.AddChanger(changer, type);
                        return;
                    }

                }

                    //If no data of that type add empty
                    var d = new DamageArgsData(0, damageType);
                    damages.Add(d);
                    d.AddChanger(changer, type);
              
            }
            
            
        }

        public void SetInfoText(InfoTextObject info, InfoTextObject subInfo)
        {
            //info.AddSection();
            info.AddTextField( self.GetNameString());
            info.AddTextField(self.subType.ToString() + " " + self.placementType.ToString(), TMPro.TextAlignmentOptions.TopRight, true);
            info.AddLineBreaker(true);

            if (armor.GetDamage(DamageArgsData.ChangerLayerType.item) != 0)
                info.AddTextField("Defence: " + Mathf.RoundToInt(armor.GetDamage(DamageArgsData.ChangerLayerType.item)));

            if (damages.Count > 0)
            {
                float sum = 0;
                foreach (var damage in damages)
                {
                    sum += damage.GetDamage(DamageArgsData.ChangerLayerType.item);
                }

                InfoTagString damageString = new InfoTagString(true, "+");

                foreach (var damage in damages)
                {
                    damageString.Add(damage.baseDamage.ToString(), damage.damageType.textColor);
                }

                info.AddTextField($"Attack: {sum}\n({damageString})");

            }

            self.equipmentEffects.Sort(sorter);

            foreach(var effect in self.equipmentEffects)
            {
                effect.SetInfoText(info, subInfo);
            }

           

        }

        EffectsInfoSorter sorter = new EffectsInfoSorter();
        public void SetInfoTextWithIcon(InfoTextObject info, InfoTextObject subInfo)
        {
            
            info.AddIconAndName(self.baseIcon, self.GetNameString());
            
            SetInfoText(info, subInfo);
        }

        public class EffectsInfoSorter : IComparer<EquipmentEffect>
        {
            public int Compare(EquipmentEffect x, EquipmentEffect y)
            {
                return x.infoSortQueuePlace.CompareTo(y.infoSortQueuePlace);
            }
        }
    }
}
