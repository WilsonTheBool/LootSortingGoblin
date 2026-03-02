using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.UI
{
    internal interface IEffectInfoProvider
    {
        public abstract bool OnBuffsCollection(ItemEventArgs.ItemSelfArgsData itemArgs, out InfoTagString info, out bool isPositive);





        public abstract bool OnRequiermentsCollection(ItemEventArgs.ItemSelfArgsData itemArgs, out InfoTagString info);



        public abstract bool OnQuestCollection(InfoText_Quest quest_prefab, out InfoText_Quest questFilled,
            ItemEventArgs.ItemSelfArgsData itemArgs, ItemEventArgs.ActorSelfArgs actorSelfArgs,
            ItemEventArgs.BattleSelfArgsData battleArgs);
        
    }
}
