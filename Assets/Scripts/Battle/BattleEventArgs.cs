using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts
{
    public class BattleEventArgs
    {
        public readonly BattleData battleData;

        public BattleEventArgs(BattleData battleData)
        {
            this.battleData = battleData;
        }
    }
}
