using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.ItemHeap
{
    public class ItemCreator : MonoBehaviour
    {
        [SerializeField]
        List<Equipment> all_items;

        [SerializeField]
        ItemEffectsFinder_SO effectFinder;

        public bool GetRandomItem_Prefab(int curentTier, out Equipment equipment)
        {
            //Add checks for min husk tier (later);

            var randomItem = all_items[SeededRandom.GetNext(0, all_items.Count)];

            equipment = randomItem;

            return true;
        }

        public bool CreateItemsNewChoice(ItemHeapData data, out List<Equipment> choices)
        {
            if(data.currentPoints <= 0)
            {
                choices = new List<Equipment>();
                return false;
            }


            int count = data.choicesCount;
            //int maxCost = data.currentPoints;
            int maxTier = data.maxItemTier;

            choices = new List<Equipment>();
            
            

            for (int i = 0; i < count; i++)
            {

                int randomTier = SeededRandom.GetNext(0, maxTier + 1);
                

                if (GetRandomItem_Prefab(randomTier, out Equipment prefab))
                {
                    Equipment item = Instantiate(prefab, this.transform);

                    item.CalculateAndSetBaseDamages(randomTier, out int fullCost);
                    
                    for(int j = 0; j < SeededRandom.GetNext(0, data.maxEffectCount + 1); j++)
                    {
                        

                        if(item.subType == Equipment.EquipmentSubType.Armor || item.subType == Equipment.EquipmentSubType.Shield)
                        {
                            if (effectFinder.GetRandomModifier(item, data.maxEffectTier, out var effect))
                            {
                                int effectTier = SeededRandom.GetNext(effect.TierValuesCalculator.startTier, data.maxEffectTier);

                                var mod = Instantiate(effect, item.transform);
                                mod.CalculateBaseStats(effectTier);
                                item.AddEffect(mod);
                            }
                            else
                            {
                                break;
                            }
                        }
                        else
                        if (effectFinder.GetRandomEffect(item, data.maxEffectTier, out var effect))
                        {
                            int effectTier = SeededRandom.GetNext(effect.TierValuesCalculator.startTier, data.maxEffectTier);

                            var eff = Instantiate(effect, item.transform);
                            eff.CalculateBaseStats(effectTier);
                            item.AddEffect(eff);

                        }
                        else
                        {
                            break;
                        }
                    }

                    choices.Add(item);
                   


                }
            }

            if(choices.Count == 0)
            {
                return false;

            }
            else
            {
                return true;
            }
        }
    }
}