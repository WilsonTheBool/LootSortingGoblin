using Mono.Cecil.Cil;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace Assets.Scripts
{
    public class Equipment: MonoBehaviour
    {
        public string displayName;

        public Sprite baseIcon;

        public EquipmentPlacementType placementType;
        public EquipmentSubType subType;

        public int tier;

        [Space]
        [Header("Damage that this equipment deals")]
        public List<EquipmentBaseDamage> baseDamages = new List<EquipmentBaseDamage>();

        [Space]
        public List<DamageModifier> damageImunities = new List<DamageModifier>();
        [Space]
        public List<DamageModifier> damageWeakneses = new List<DamageModifier>();

        [Space]
        public List<DamageModifier> otherModifiers = new List<DamageModifier>();

        [Space]
        [Header("Effects")]
        public List<EquipmentEffect> equipmentEffects = new List<EquipmentEffect>();


        public int BaseArmor;

        public void ApplyImunities(List<DamageData> enemyDamages, BattleEventArgs battleArgs)
        {
            foreach (DamageData damage in enemyDamages)
            {
                foreach (DamageModifier mod in damageImunities)
                {
                    if(mod == null) continue;

                    mod.ChangeDamage(damage, battleArgs);
                }
            }
        }

        public void ApplyWeakness(List<DamageData> enemyDamages, BattleEventArgs battleArgs)
        {
            foreach(DamageData damage in enemyDamages)
            {
                foreach(DamageModifier mod in damageWeakneses)
                {
                    if (mod == null) continue;

                    mod.ChangeDamage(damage, battleArgs);
                }
            }
        }

        public List<DamageData> GetDamageWithPersonalEffects(EquipmentEventArgs args)
        {
            List<DamageData> damages = new List<DamageData>(baseDamages.Count);

            foreach (var baseDamage in baseDamages)
            {
                var data = baseDamage.ToDamageData();
                data.source = args.owner;
                data.equipmentSource = args.equipmnet;
                damages.Add(data);
            }

            foreach(var effect in equipmentEffects)
            {
                if(effect == null) continue; 

                if(effect.OnGetBaseDamage(args, out DamageData[] datas))
                {
                    damages.AddRange(datas);
                }
            }

            return damages;
        }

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
        public class EquipmentBaseDamage
        {
            public int baseDamage;
            public DamageTypeData damageType;

            public DamageData ToDamageData()
            {
                return new DamageData(baseDamage, damageType);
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
        public virtual string GetNameString()
        {
            if (isNameChached)
            {
                return chachedName;
            }

            List<string> strings = new List<string>();

            strings.Add(displayName);

            foreach(var effect in equipmentEffects)
            {
                if (effect.sharedData.isDisplayOnItemName)
                {
                    string color = ColorUtility.ToHtmlStringRGB(effect.sharedData.GetColor());
                    strings.Add($"<Color=#{color}>{effect.sharedData.displayName}</Color>");
                }
            }

            if(tier>0)
                strings.Add("+" + tier);

            isNameChached = true;
            chachedName = string.Join(" ", strings);

            return chachedName;
        }


        public enum EquipmentPlacementType
        {
            None,
            Weapon_MainHand,
            Weapon_OtherHand,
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
