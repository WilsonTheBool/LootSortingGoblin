using Assets.Scripts.ItemEventArgs;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.ModifierConditions
{
    [CreateAssetMenu(menuName = "ScriptableObjects/Condition_DamageType")]
    public class Condition_DamageType : ModifierCondition
    {
        [SerializeField]
        DamageTypeData damageType;
        

        protected override bool OnModify_Actor(ActorSelfArgs actorArgs, ItemSelfArgsData args, out List<DamageArgsData> damagesToModify)
        {
            damagesToModify = new List<DamageArgsData>();

            foreach(var item in actorArgs.itemArgs)
            foreach (var damage in item.damages)
            {
                if (damage.damageType == damageType)
                {
                    damagesToModify.Add(damage);
                }
            }

            if (damagesToModify.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        protected override bool OnModify_Battle(BattleSelfArgsData battleArgs, ActorSelfArgs actorArgs, ItemSelfArgsData itemArgs, out List<DamageArgsData> damagesToModify)
        {
            damagesToModify = new List<DamageArgsData>();
            if (affectsSelfParty)
            {
                if (actorArgs.self.isAlly)
                {
                    foreach(var actor in battleArgs.allyParty)
                    {
                        foreach(var item in actor.itemArgs)
                        {
                            foreach (var damage in item.damages)
                            {
                                if(damage.damageType == damageType)
                                {
                                    damagesToModify.Add(damage);
                                }
                            }
                        }
                    }
                }
                else
                {
                    foreach (var actor in battleArgs.enemyParty)
                    {
                        foreach (var item in actor.itemArgs)
                        {
                            foreach (var damage in item.damages)
                            {
                                if (damage.damageType == damageType)
                                {
                                    damagesToModify.Add(damage);
                                }
                            }
                        }
                    }
                }
            }

            if (affectsOtherParty)
            {
                if (!actorArgs.self.isAlly)
                {
                    foreach (var actor in battleArgs.allyParty)
                    {
                        foreach (var item in actor.itemArgs)
                        {
                            foreach (var damage in item.damages)
                            {
                                if (damage.damageType == damageType)
                                {
                                    damagesToModify.Add(damage);
                                }
                            }
                        }
                    }
                }
                else
                {
                    foreach (var actor in battleArgs.enemyParty)
                    {
                        foreach (var item in actor.itemArgs)
                        {
                            foreach (var damage in item.damages)
                            {
                                if (damage.damageType == damageType)
                                {
                                    damagesToModify.Add(damage);
                                }
                            }
                        }
                    }
                }
            }

            return damagesToModify.Count > 0;        
        }

        protected override bool OnModify_Item(ItemSelfArgsData args, out List<DamageArgsData> damagesToModify)
        {
            damagesToModify = new List<DamageArgsData>();

            foreach(var damage in args.damages)
            {
                if(damage.damageType == damageType)
                {
                    damagesToModify.Add(damage);
                }
            }

            if (damagesToModify.Count > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}