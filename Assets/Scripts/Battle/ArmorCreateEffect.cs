using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public class ArmorCreateEffect : EquipmentEffect
    {
        public int baseArmor;

        public override bool OnGetBaseDamage(EquipmentEventArgs args, out DamageData[] datas)
        {
            datas = null;
            return false;
        }
    }
}