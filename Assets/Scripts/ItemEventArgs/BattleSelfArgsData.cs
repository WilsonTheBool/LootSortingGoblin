using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.ItemEventArgs
{
    public class BattleSelfArgsData
    {
        public List<ActorSelfArgs> allyParty;

        public List<ActorSelfArgs> enemyParty;

        public void RemoveItem(Equipment item, BattleActor actor)
        {
            foreach(var effect in item.equipmentEffects)
            {
                if(effect.condition == null || 
                    (effect.condition.affectsSelfParty && actor.isAlly) || (effect.condition.affectsOtherParty && !actor.isAlly))
                {
                    foreach(ActorSelfArgs ally in allyParty)
                    {
                        ally.RemoveItem(item);
                    }
                }

                if (effect.condition == null ||
                    (effect.condition.affectsSelfParty && !actor.isAlly) || (effect.condition.affectsOtherParty && actor.isAlly))
                {
                    foreach (ActorSelfArgs enemy in enemyParty)
                    {
                        enemy.RemoveItem(item);
                    }
                }
            }
        }

        }
}
