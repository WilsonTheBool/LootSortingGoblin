using Assets.Scripts.ItemEventArgs;
using Assets.Scripts.ItemHeap;
using Assets.Scripts.UI;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    /// <summary>
    /// Base Class for all item effects
    /// </summary>
    public abstract class EquipmentEffect : PointCostObject, IComparable<EquipmentEffect>, IEffectInfoProvider
    {
        public EffectShareData_SO sharedData;

        public ModifierCondition condition;

        public int tier;

        public TierValuesCalculator TierValuesCalculator;
        protected TierValuesCalculator.TierValuesData tierData;

        public bool UseOnItemCollection;
        public bool UseOnActorCollection;
        public bool UseOnBattleCollection;

        public int infoSortQueuePlace = 0;
        public bool useMainInfoPanel;

        public void OnItemCollection(ItemSelfArgsData args)
        {
            if (UseOnItemCollection)
            {
                
                On_ItemCollection(args);
            }
        }

        public void OnActorCollection(ActorSelfArgs args, ActorSelfArgs actorArgs, ItemSelfArgsData itemArgs)
        {
            if (UseOnActorCollection)
            {
                On_ActorCollection(args, itemArgs);
            }
        }

        public void OnBattleCollection(BattleSelfArgsData args, ActorSelfArgs actorArgs, ItemSelfArgsData itemArgs)
        {
            if (UseOnBattleCollection)
            {
                On_BattleCollection(args, actorArgs,itemArgs);
            }
        }

        protected virtual void On_ItemCollection(ItemSelfArgsData args)
        {

        }

        protected virtual void On_ActorCollection(ActorSelfArgs args, ItemSelfArgsData itemArgs)
        {

        }

        protected virtual void On_BattleCollection(BattleSelfArgsData args, ActorSelfArgs actorArgs, ItemSelfArgsData itemArgs)
        {

        }

        protected bool TryGetConditionalDamages(ItemSelfArgsData args, out List<DamageArgsData> damages)
        {
            if(condition == null)
            {
                damages = args.damages;
                return true;
            }
            else
            {
                return condition.CanModify_Item(args, out damages);
            }

        }

        public virtual void CalculateBaseStats(int tier)
        {
            this.tier = tier;
            tierData = TierValuesCalculator.GetRandomized(tier);
            PointCost = GetPointCost(tierData);
            SetBaseStats(tierData);
        }

        public abstract void SetBaseStats(TierValuesCalculator.TierValuesData tierData);

        public ItemHeap.OwnershipData_SO ownershipData_SO 
        { 
            get 
            {
                return sharedData.ownershipData_SO; 
            } 
        }

        public virtual int GetPointCost(TierValuesCalculator.TierValuesData tierData)
        {
            return tierData.cost;
        }

        public int CompareTo(EquipmentEffect other)
        {
            return TierValuesCalculator.CompareTo(other.TierValuesCalculator);
        }

        public virtual void SetInfoText(InfoTextObject info, InfoTextObject subInfo)
        {
            return;
        }

        public void SetInfoTextWithIcon(InfoTextObject info, InfoTextObject subInfo)
        {
            SetInfoText(info, subInfo);
        }

        public virtual bool OnBuffsCollection(ItemSelfArgsData itemArgs, out InfoTagString info, out bool isPositive)
        {
            info = null;
            isPositive=false;
            return false;
        }

        public virtual bool OnRequiermentsCollection(ItemSelfArgsData itemArgs, out InfoTagString info)
        {
            info = null;
            return false;
        }

        public virtual bool OnQuestCollection(InfoText_Quest quest_prefab, out InfoText_Quest questFilled, ItemSelfArgsData itemArgs, ActorSelfArgs actorSelfArgs, BattleSelfArgsData battleArgs)
        {
            questFilled = null;
            return false;
        }
    }
}