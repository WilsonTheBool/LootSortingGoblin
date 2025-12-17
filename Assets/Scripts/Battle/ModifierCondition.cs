using UnityEditor;
using UnityEngine;

namespace Assets.Scripts
{
    
    public abstract class ModifierCondition : ScriptableObject
    {
        public abstract bool CanModify(DamageData damageArgs, BattleEventArgs battleArgs);
    }
}