using Assets.Scripts.Utility;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.ItemHeap
{
    //[CreateAssetMenu(menuName = "ScriptableObjects/Creators/EffectsCreator")]
    public class ItemEffectsFinder_SO : MonoBehaviour, IStartUpObject
    {
        [SerializeField] EquipmentEffect[] all_effects;
        [SerializeField] DamageModifier[] all_modifiers;

        [SerializeField] OwnershipData_SO[] all_ownershoDatas;

        public List<FinderData> all_finderDatas;

        public void SetUp()
        {
            foreach(var owner in all_ownershoDatas)
            {
                all_finderDatas.Add(new FinderData(owner));
            }

            foreach(var effect in all_effects)
            {
                FindData(effect.ownershipData_SO).effects.Add(effect);
            }

            foreach (var mod in all_modifiers)
            {
                FindData(mod.ownershipData_SO).modifiers.Add(mod);
            }

            foreach(FinderData data in all_finderDatas)
            {
                data.Sort();
            }
        }

        public bool GetRandomModifier(Equipment equipment, int maxTier, out DamageModifier modifier)
        {
            return FindData(FIndOwnership(equipment)).GetRandomModifier(maxTier, out modifier);
        }

        public bool GetRandomEffect(Equipment equipment, int maxTier, out EquipmentEffect effect)
        {
            return FindData(FIndOwnership(equipment)).GetRandomEffect(maxTier, out effect);
        }

        private FinderData FindData(OwnershipData_SO ownership)
        {
            foreach (FinderData finderData in all_finderDatas)
            {
                if (finderData.ownership == ownership)
                {
                    return finderData;
                }
            }

            return null;
        }

        OwnershipData_SO FIndOwnership(Equipment equipment)
        {
            foreach(var own in all_ownershoDatas)
            {
                if (own.CanAdd(equipment))
                {
                    return own; 
                }
            }

            return null;
        }

        public void OnStartUp()
        {
            SetUp();
        }

        [System.Serializable]
        public class FinderData
        {
            public OwnershipData_SO ownership;
            public List<EquipmentEffect> effects = new List<EquipmentEffect>(32);
            public List<DamageModifier> modifiers = new List<DamageModifier>(32);

            public FinderData(OwnershipData_SO ownership)
            {
                this.ownership = ownership;
            }

            public void Sort()
            {
                effects.Sort();
                modifiers.Sort();
            }

            public bool GetRandomEffect(int maxTier, out EquipmentEffect effect)
            {
                

                if(effects.Count == 0 || !effects[0].TierValuesCalculator.CanGetTier(maxTier))
                {
                    effect = null;
                    return false;
                }

                int maxEffects = effects.Count;

                int index = 0;

                foreach (EquipmentEffect effectData in effects)
                {
                    if(!effectData.TierValuesCalculator.CanGetTier(maxTier))
                    {
                        maxEffects = index;
                        break;
                    }
                    else
                    {
                        index++;
                    }
                }

               
                effect = effects[SeededRandom.GetNext(0, maxEffects)];
                return true;
            }

            public bool GetRandomModifier(int maxTier, out DamageModifier modifier)
            {


                if (modifiers.Count == 0 || !modifiers[0].TierValuesCalculator.CanGetTier(maxTier))
                {
                    modifier = null;
                    return false;
                }


                int maxModifiers = modifiers.Count - 1;

                int index = 0;

                foreach (DamageModifier effectData in modifiers)
                {
                    if (!effectData.TierValuesCalculator.CanGetTier(maxTier))
                    {
                        maxModifiers = index;
                        break;
                    }
                    else
                    {
                        index++;
                    }
                }


                modifier = modifiers[SeededRandom.GetNext(0, maxModifiers)];

                return true;
            }
        }
    }
}