using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class DamageModifier: MonoBehaviour
    {
        [SerializeField]
        public bool isPersonal = true;

        public bool targetSelf = false;

        public float ammount;

        public ModifierType modifierType;

        public ModifierCondition modifierCondition;

        public void ChangeDamage(DamageData damage, BattleEventArgs battleArgs)
        {
            //(For example enemy immunities should NOT affect its damage even of same type)
            if ((!targetSelf && damage.IsPersonal()) || (targetSelf && !damage.IsPersonal()))
            {
                return;
            }

            if (modifierCondition != null )
            {
                if(modifierCondition.CanModify(damage, battleArgs))
                {
                    MakeChange(damage, battleArgs);
                }
            }
            else
            {
                MakeChange(damage, battleArgs);
            }
        }

        protected virtual void MakeChange(DamageData dataToChange, BattleEventArgs battleArgs)
        {
            

            if(modifierType == ModifierType.Add)
            {

                    dataToChange.changedDamage += Mathf.RoundToInt(ammount);
            }
            else
            {
                if(modifierType == ModifierType.Multiply)
                {
                    if(!isPersonal)
                        dataToChange.changedDamage += Mathf.RoundToInt(dataToChange.changedDamage *(ammount - 1));
                    else
                    {
                        if (dataToChange.source.isAlly)
                        {
                            dataToChange.changedDamage += Mathf.RoundToInt(((ammount - 1) * dataToChange.changedDamage) /
                                battleArgs.battleData.enemyActors.Length);
                        }
                        else
                        {
                            dataToChange.changedDamage += Mathf.RoundToInt(((ammount - 1) * dataToChange.changedDamage) /
                                battleArgs.battleData.allyActors.Length);
                        }
                            
                    }
                }
            }
        }

        public enum ModifierType
        {
            Add,
            Multiply,
        }
    }
}
