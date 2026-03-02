using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    public class BattleData: MonoBehaviour
    {
        public BattleActor[] allyActors;

        public BattleActor[] enemyActors;

        List<DamageData> allyDamages = new List<DamageData>();
        List<DamageData> enemyDamages = new List<DamageData>();

        int allyArmorSum;
        int enemyArmorSum;

        BattleEventArgs BattleEventArgs;
        private void Awake()
        {
            BattleEventArgs = new BattleEventArgs(this);
        }

        private void PrintDamageData(DamageData damageData)
        {
            Debug.Log(damageData.source.name + ": " + damageData.baseDamage + "->" +
                damageData.changedDamage + "(" + damageData.DamageType.typeName + ")");
        }

        private void Start()
        {
            CalculatePower();

            foreach (var damage in allyDamages)
            {
                PrintDamageData(damage);
            }

            foreach (var damage in enemyDamages)
            {
                PrintDamageData(damage);
            }

        }
        public void CalculatePower()
        {
            ////Calculate damage from all weapons 
            //allyDamages.Clear();
            //enemyDamages.Clear();

            ////Ally Damage Calc.................
            //foreach (var actor in allyActors)
            //{
            //    //allyDamages.AddRange(actor.GetAllBaseDamage(BattleEventArgs));
            //}
            
            //foreach(var actor in enemyActors)
            //{
            //    //actor.ApplyWeaknessesToDamages(allyDamages, BattleEventArgs);
            //}

            //foreach (var actor in enemyActors)
            //{
            //    //actor.ApplyImutitiesToDamages(allyDamages, BattleEventArgs);
            //}
            ////...................................


            ////Enemy Damage Calc.................
            //foreach (var actor in enemyActors)
            //{
            //    enemyDamages.AddRange(actor.GetAllBaseDamage(BattleEventArgs));
            //}

            //foreach (var actor in allyActors)
            //{
            //    actor.ApplyWeaknessesToDamages(enemyDamages, BattleEventArgs);
            //}

            //foreach (var actor in allyActors)
            //{
            //    actor.ApplyImutitiesToDamages(enemyDamages, BattleEventArgs);
            //}
            ////...................................


            ////Calculate all armor from all armor
            //allyArmorSum = 0;
            //foreach (var actor in allyActors)
            //{
            //    allyArmorSum += actor.GetArmorSum();
            //}

            //enemyArmorSum = 0;
            //foreach (var actor in enemyActors)
            //{
            //    enemyArmorSum += actor.GetArmorSum();
            //}
        }
    }
}
