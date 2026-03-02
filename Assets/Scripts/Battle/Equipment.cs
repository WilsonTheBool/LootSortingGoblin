using Assets.Scripts.ItemHeap;
using Assets.Scripts.UI;
using Mono.Cecil.Cil;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Assets.Scripts.ItemEventArgs;
using Assets.Scripts.ActorVisuals;
using UnityEngine.Timeline;

namespace Assets.Scripts
{
    public class Equipment: PointCostObject
    {
        public string displayName;

        public Sprite baseIcon;

        public EquipmentPlacementType placementType;
        public EquipmentSubType subType;

        public int tier;

        public ItemSelfArgsData itemArgs;

        public ActorVisual visual;

        [Space]
        [Header("Damage that this equipment deals")]
        public List<EquipmentBaseDamage> baseDamages = new List<EquipmentBaseDamage>();

        [Space]
        public List<EquipmentEffect> equipmentEffects = new List<EquipmentEffect>();

        public void CalculateAndSetBaseDamages(int ItemTier, out int FullBaseCost)
        {
            FullBaseCost = 0;

            tier = ItemTier;

            foreach (var baseDamage in baseDamages)
            {
                var data = baseDamage.tierValuesCalculator.GetRandomized(tier);

                if(data != null)
                {
                    baseDamage.SetBase(data.value);

                    FullBaseCost += data.cost;
                }

            }

            if (armorValuesCalculator != null)
            {
                var data = armorValuesCalculator.GetRandomized(tier);

                if(data != null)
                {
                    BaseArmor = data.value;
                    FullBaseCost += data.cost;
                }


            }

            PointCost = FullBaseCost;
        }

        //public void AddModifier(DamageModifier modifier)
        //{
        //    if (modifier == null) return;

        //    if(modifier.modifierBehaviour == DamageModifier.ModifierBehaviour.Immunities)
        //    {
        //        damageImunities.Add(modifier);
        //        return;
        //    }
        //    if (modifier.modifierBehaviour == DamageModifier.ModifierBehaviour.Weakness)
        //    {
        //        damageWeakneses.Add(modifier);
        //        return;
        //    }
        //    if (modifier.modifierBehaviour == DamageModifier.ModifierBehaviour.Other)
        //    {
        //        otherModifiers.Add(modifier);
        //        return;
        //    }
        //}

        public void AddEffect(EquipmentEffect equipmentEffect)
        {
            equipmentEffects.Add(equipmentEffect);

        }

        public int BaseArmor;


        public TierValuesCalculator armorValuesCalculator;

        public bool IsShareItem
        {
            get { return this != null && placementType == EquipmentPlacementType.Weapon_Both; }
        }

        //public void ApplyImunities(List<DamageData> enemyDamages, BattleEventArgs battleArgs)
        //{
        //    foreach (DamageData damage in enemyDamages)
        //    {
        //        foreach (DamageModifier mod in damageImunities)
        //        {
        //            if(mod == null) continue;

        //            mod.ChangeDamage(damage, battleArgs);
        //        }
        //    }
        //}

        //public void ApplyWeakness(List<DamageData> enemyDamages, BattleEventArgs battleArgs)
        //{
        //    foreach(DamageData damage in enemyDamages)
        //    {
        //        foreach(DamageModifier mod in damageWeakneses)
        //        {
        //            if (mod == null) continue;

        //            mod.ChangeDamage(damage, battleArgs);
        //        }
        //    }
        //}

        //public List<DamageData> GetDamageWithPersonalEffects(EquipmentEventArgs args)
        //{
        //    List<DamageData> damages = new List<DamageData>(baseDamages.Count);

        //    foreach (var baseDamage in baseDamages)
        //    {
        //        var data = baseDamage.ToDamageData();
        //        data.source = args.owner;
        //        data.equipmentSource = args.equipmnet;
        //        damages.Add(data);
        //    }

        //    foreach(var effect in equipmentEffects)
        //    {
        //        if(effect == null) continue; 

        //        if(effect.OnGetBaseDamage(args, out DamageData[] datas))
        //        {
        //            damages.AddRange(datas);
        //        }
        //    }

        //    return damages;
        //}

        public void AddEquipmnetDamage(int damage, DamageTypeData type)
        {
            bool contains = false;
            foreach(var baseDamage in baseDamages)
            {
                if(baseDamage.damageType == type)
                {
                    baseDamage.baseDamage += damage;
                    contains = true;
                }
            }

            if (!contains)
            {
                baseDamages.Add(new EquipmentBaseDamage(damage, type));
            }
        }

        [System.Serializable]
        public class EquipmentBaseDamage: IInfoTextProvider
        {
            public int baseDamage;
            public DamageTypeData damageType;

            public TierValuesCalculator tierValuesCalculator;

            public DamageData ToDamageData()
            {
                return new DamageData(baseDamage, damageType);
            }

            public void SetBase(int newValue)
            {
                baseDamage = newValue; 
            }

            public void SetInfoText(InfoTextObject info, InfoTextObject subInfo)
            {
                throw new NotImplementedException();
            }

            public void SetInfoTextWithIcon(InfoTextObject info, InfoTextObject subInfo)
            {
                throw new NotImplementedException();
            }

            public EquipmentBaseDamage(int baseDamage, DamageTypeData damageType)
            {
                this.baseDamage = baseDamage;
                this.damageType = damageType;
            }
        }

        public virtual void OnEquip(EquipmentEventArgs args)
        {

        }

        public virtual void OnUnequip(EquipmentEventArgs args)
        {

        }


        private bool isNameChached = false;
        private string chachedName;

        private class EffectNameHolder
        {
            public EffectShareData_SO data;
            public string name;
            public int count;

            public string GetName()
            {
                if(count > 1)
                {
                    return name + "*";
                }
                else
                {
                    return name;
                }
            }

            public EffectNameHolder(string name, EffectShareData_SO data)
            {
                this.name = name;
                count = 1;
                this.data = data;
            }
        }

        private void AddEffectName(string name, EffectShareData_SO data, List<EffectNameHolder> effects)
        {
            foreach (var effect in effects)
            {
                if (effect.data == data)
                {
                    effect.count++;
                    return;
                }
            }

            effects.Add(new EffectNameHolder(name, data));
        }

        public virtual string GetNameString()
        {
            List<EffectNameHolder> effectNames = new List<EffectNameHolder> ();

            if (isNameChached)
            {
                return chachedName;
            }

            

            var infoString = new InfoTagString(true, " ");

            //List<string> strings = new List<string>();

            infoString.Add(displayName);

            

            foreach (var effect in equipmentEffects)
            {
                if (effect.sharedData.isDisplayOnItemName)
                {
                    InfoTagString effectStrign = new InfoTagString();
                    effectStrign.Add(effect.sharedData.displayName, effect.sharedData.GetColor());

                    AddEffectName(effectStrign.ToString(), effect.sharedData, effectNames);
                }
            }

            foreach (var effect in effectNames)
            {
                infoString.Add(effect.GetName());
            }

            if(tier>0)
                infoString.Add("+" + tier);

            isNameChached = true;
            chachedName = infoString.ToString();

            return chachedName;
        }



        public override int GetFullCost()
        {
            int cost = PointCost;

            foreach (var effect in equipmentEffects)
            {
                cost += effect.GetFullCost();
            }

            //foreach(var mod in damageImunities)
            //{
            //    cost += mod.GetFullCost();
            //}

            //foreach (var mod in damageWeakneses)
            //{
            //    cost += mod.GetFullCost();
            //}

            //foreach (var mod in otherModifiers)
            //{
            //    cost += mod.GetFullCost();
            //}

            return cost;    
        }
        //public void SetInfoText(InfoTextObject info, InfoTextObject subInfo)
        //{
        //    //info.AddSection();
            //info.AddTextField(GetNameString());
            //info.AddTextField(subType.ToString() + " " + placementType.ToString(), TMPro.TextAlignmentOptions.TopRight, true);
            //info.AddLineBreaker(true);

            //if (BaseArmor != 0)
            //    info.AddTextField("Defence: " + BaseArmor);

            //if (baseDamages.Count > 0)
            //{
            //    int sum = 0;
            //    foreach (var damage in baseDamages)
            //    {
            //        sum += damage.baseDamage;
            //    }

            //    InfoTagString damageString = new InfoTagString(true, "+");

            //    foreach (var damage in baseDamages)
            //    {
            //        damageString.Add(damage.baseDamage.ToString(), damage.damageType.textColor);
            //    }

            //    info.AddTextField($"Attack: {sum}\n({damageString})");

            //}

            //if (damageImunities.Count > 0 || damageWeakneses.Count > 0)
            //{
            //    info.AddLineBreaker();

            //    info.AddTextField("Gives Resistances:");

            //    foreach (var damage in damageImunities)
            //    {
            //        damage.SetInfoText(info, subInfo);
            //    }

            //    foreach (var damage in damageWeakneses)
            //    {
            //        damage.SetInfoText(info, subInfo);
            //    }
            //}

        //}

        //public void SetInfoTextWithIcon(InfoTextObject info, InfoTextObject subInfo)
        //{
        //    info.AddSection();
        //    info.AddIconAndName(baseIcon, GetNameString());
        //    info.AddTextField(subType.ToString() + " " + placementType.ToString(), TMPro.TextAlignmentOptions.TopRight, true);
        //    info.AddLineBreaker(true);

        //    if(BaseArmor != 0)
        //    info.AddTextField("Defence: " + BaseArmor);

        //    if(baseDamages.Count > 0)
        //    {
        //        int sum = 0;
        //        foreach (var damage in baseDamages)
        //        {
        //            sum += damage.baseDamage;
        //        }

        //        InfoTagString damageString = new InfoTagString(true, "+");
                
        //        foreach (var damage in baseDamages)
        //        {
        //            damageString.Add(damage.baseDamage.ToString(), damage.damageType.textColor);
        //        }

        //        info.AddTextField($"Attack: {sum}\n({damageString})");

        //    }

        //    if(damageImunities.Count > 0 || damageWeakneses.Count > 0)
        //    {
        //        info.AddLineBreaker();

        //        info.AddTextField("Gives Resistances:");

        //        foreach(var damage in damageImunities)
        //        {
        //            damage.SetInfoText(info, subInfo);
        //        }

        //        foreach (var damage in damageWeakneses)
        //        {
        //            damage.SetInfoText(info, subInfo);
        //        }
        //    }
            
        //}

        public enum EquipmentPlacementType
        {
            None,
            Weapon_MainHand,
            Weapon_OtherHand,
            Weapon_Any,
            Weapon_Both,
            Armor_Head,
            Armor_Chest,
            Armor_Legs,
            Accessory,
        }

        public enum EquipmentSubType
        {
            None,
            Sword,
            Dagger,
            Mace,
            Shield,
            Bow,
            Arrows,
            Armor,
            Jewlery,
        }
    }

    
}
