using System.Collections;
using UnityEngine;

namespace Assets.Scripts
{
    public abstract class EquipmentEffect : MonoBehaviour
    {
        public EffectShareData_SO sharedData;


        public virtual bool OnGetArmor(EquipmentEventArgs args, out DamageData[] datas)
        {
            datas = null;
            return false;
        }

        public virtual bool OnGetBaseDamage(EquipmentEventArgs args, out DamageData[] datas)
        {
            datas =null;
            return false;
        }

       
    }
}