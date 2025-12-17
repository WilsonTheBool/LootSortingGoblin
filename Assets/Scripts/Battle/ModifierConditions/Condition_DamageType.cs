using System.Collections;
using UnityEngine;

namespace Assets.Scripts.ModifierConditions
{
    [CreateAssetMenu(menuName = "ScriptableObjects/Condition_DamageType")]
    public class Condition_DamageType : ModifierCondition
    {
        [SerializeField]
        DamageTypeData damageType;

        public override bool CanModify(DamageData damageArgs, BattleEventArgs battleArgs)
        {
            return damageArgs.DamageType == damageType;
        }
    }
}