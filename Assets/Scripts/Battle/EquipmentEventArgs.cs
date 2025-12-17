using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts
{
    public class EquipmentEventArgs
    {
        public Equipment equipmnet;
        public BattleActor owner;
        public BattleData data;

        public EquipmentEventArgs(Equipment equipmnet, BattleActor owner, BattleData data)
        {
            this.equipmnet = equipmnet;
            this.owner = owner;
            this.data = data;
        }
    }
}
