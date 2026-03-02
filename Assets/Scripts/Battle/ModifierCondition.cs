using Assets.Scripts.ItemEventArgs;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts
{
    
    public abstract class ModifierCondition : ScriptableObject
    {
        public bool isItemCondition;
        public bool isActorCondition;

        [Space]
        public bool isBattleCondition;
        public bool affectsSelfParty;
        public bool affectsOtherParty;

        

        public bool CanModify_Item(ItemSelfArgsData args, out List<DamageArgsData> damagesToModify)
        {
            if (isItemCondition)
            {
                return OnModify_Item(args, out damagesToModify);
            }

            damagesToModify = new List<DamageArgsData>();
            return false;
        }

        public bool CanModify_Actor(ActorSelfArgs actorArgs, ItemSelfArgsData args, out List<DamageArgsData> damagesToModify)
        {
            if (isActorCondition)
            {
                return OnModify_Actor(actorArgs, args, out damagesToModify);
            }

            damagesToModify = new List<DamageArgsData>();
            return false;
        }

        public bool CanModify_Battle(BattleSelfArgsData battleArgs, ActorSelfArgs actorArgs, ItemSelfArgsData itemArgs, out List<DamageArgsData> damagesToModify)
        {
            if (isBattleCondition)
            {
                return OnModify_Battle(battleArgs, actorArgs, itemArgs, out damagesToModify);
            }

            damagesToModify = new List<DamageArgsData>();
            return false;
        }

        protected abstract bool OnModify_Item(ItemSelfArgsData args, out List<DamageArgsData> damagesToModify);
        protected abstract bool OnModify_Actor(ActorSelfArgs actorArgs, ItemSelfArgsData args, out List<DamageArgsData> damagesToModify);
        protected abstract bool OnModify_Battle(BattleSelfArgsData battleArgs, ActorSelfArgs actorArgs,ItemSelfArgsData itemArgs, out List<DamageArgsData> damagesToModify);

        //public abstract bool CanModify(DamageData damageArgs, BattleEventArgs battleArgs);
    }
}