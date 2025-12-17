using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class DamageCreationEffect : EquipmentEffect
    {

        public int baseDamage;

        public DamageTypeData damageType;

        

        public override bool OnGetBaseDamage(EquipmentEventArgs args, out DamageData[] datas)
        {
            datas = new DamageData[1] { new DamageData(baseDamage, damageType) { source = args.owner, equipmentSource = args.equipmnet } };
            return true;
        }
    }
}