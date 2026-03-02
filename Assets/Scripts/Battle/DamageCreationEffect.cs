using Assets.Scripts.ItemEventArgs;
using Assets.Scripts.ItemHeap;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class DamageCreationEffect : EquipmentEffect
    {

        public float baseDamage;

        public DamageTypeData damageType;

        protected override void On_ItemCollection(ItemSelfArgsData args)
        {
            args.AddChanger(new DamageChanger(this, baseDamage, DamageChanger.ChangeType.Add), damageType,
                DamageArgsData.ChangerLayerType.item, true);
        }

        public override int GetFullCost()
        {
            if(tierData != null) 
                return tierData.cost;
            else
                return base.GetFullCost();
        }

        public override void SetBaseStats(TierValuesCalculator.TierValuesData tierData)
        {
            baseDamage = tierData.value;
        }
    }
}