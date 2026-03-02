using Assets.Scripts.ItemEventArgs;
using Assets.Scripts.ItemHeap;
using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

namespace Assets.Scripts
{
    /// <summary>
    /// Conditional modifier of item values. For immunities and weakneses
    /// </summary>
    public class DamageModifier: EquipmentEffect, IComparable<DamageModifier>, IEffectInfoProvider
    {
        [SerializeField]
        public bool targetAlly = true;

        public bool targetWholeParty = false;

        public float ammount;

        public ModifierBehaviour modifierBehaviour;

        public DamageChanger.ChangeType modifierType;



        [TextArea]
        public string tagString;

        public override void SetBaseStats(TierValuesCalculator.TierValuesData tierData)
        {
            ammount = tierData.value / 100f;
        }

         

        protected override void On_BattleCollection(BattleSelfArgsData args, ActorSelfArgs actorArgs, ItemSelfArgsData itemArgs)
        {

            if (condition.CanModify_Battle(args, actorArgs, itemArgs, out var damages))
            {
                if (!targetWholeParty)
                {
                    //Self change (most common?)
                    foreach(var item in actorArgs.itemArgs)
                    {
                        if (item.armor.baseDamage > 0)
                            item.AddChanger_Armor(new DamageChanger(this, ammount, modifierType), DamageArgsData.ChangerLayerType.party);
                    }
                }
                else
                {
                    if ((targetAlly && actorArgs.self.isAlly) ||
                        (!targetAlly && !actorArgs.self.isAlly))
                    {
                        foreach(var actor in args.allyParty)
                        {
                            foreach (var item in actor.itemArgs)
                            {
                                if(item.armor.baseDamage > 0)
                                    item.AddChanger_Armor(new DamageChanger(this, ammount, modifierType), DamageArgsData.ChangerLayerType.party);
                            }
                        }
                    }
                    else if(targetAlly && !actorArgs.self.isAlly ||
                        (!targetAlly && actorArgs.self.isAlly))
                    {
                        foreach (var actor in args.enemyParty)
                        {
                            foreach (var item in actor.itemArgs)
                            {
                                item.AddChanger_Armor(new DamageChanger(this, ammount, modifierType), DamageArgsData.ChangerLayerType.party);
                            }
                        }
                    }
                }
            }
        }

        public override void SetInfoText(InfoTextObject mainInfo, InfoTextObject subInfo)
        {
            InfoTextObject info;
            if (!useMainInfoPanel)
            {
                info = subInfo;
            }
            else
            {
                info = mainInfo;
            }

            if (info.IsEmpty())
            {
                info.AddSection();
            }
           
                InfoTagString infoTagString = new InfoTagString();

                infoTagString.Add(tagString);

                if (ammount <= 0)
                {

                    infoTagString.AddVariable(Mathf.RoundToInt(ammount * 100).ToString(), info.data.RedNegativeTextColor);
                }
                else
                {
                    infoTagString.AddVariable(Mathf.RoundToInt(ammount * 100).ToString(), info.data.BluePositiveTextColor);
                }

                
            info.AddTextField(infoTagString.ToString());
        }



        public override bool OnBuffsCollection(ItemSelfArgsData itemArgs, out InfoTagString info, out bool isPositive)
        {
            if (ammount == 0) return base.OnBuffsCollection(itemArgs, out info, out isPositive);

            info = new InfoTagString();

            info.Add(tagString);
            info.AddVariable(Mathf.RoundToInt(ammount * 100).ToString());

            isPositive = ammount > 0;

            
            return true;
        }

        public int CompareTo(DamageModifier other)
        {
            return TierValuesCalculator.CompareTo(other.TierValuesCalculator);
        }

        public enum ModifierBehaviour
        {
            Other,
            Immunities,
            Weakness,
            
        }

        public enum ModifierType
        {
            Add,
            Multiply,
        }
    }
}
