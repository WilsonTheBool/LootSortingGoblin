using Assets.Scripts.ItemEventArgs;
using Assets.Scripts.ItemHeap;
using System.Collections;
using UnityEngine;
using static DamageTypeData;

namespace Assets.Scripts
{
    public class ArmorCreateEffect : EquipmentEffect
    {
        public int baseArmor;

        protected override void On_ItemCollection(ItemSelfArgsData args)
        {
            args.AddChanger_Armor(new DamageChanger(this, baseArmor, DamageChanger.ChangeType.Add),
                DamageArgsData.ChangerLayerType.item);
        }

        public override void SetBaseStats(TierValuesCalculator.TierValuesData tierData)
        {
            baseArmor = tierData.value;
        }

        
    }
}