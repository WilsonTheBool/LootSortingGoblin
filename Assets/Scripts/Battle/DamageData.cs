using System;
using System.Collections.Generic;

namespace Assets.Scripts
{
    public class DamageData: IEquatable<DamageData>
    {
        public readonly int baseDamage;

        public int changedDamage;

        public DamageTypeData DamageType;

        public Equipment equipmentSource;
        public BattleActor source;
        
        public DamageData(int baseDamage, DamageTypeData type)
        {
            this.baseDamage = baseDamage;
            this.DamageType = type;
            this.changedDamage = this.baseDamage;
        }

        public bool IsPersonal()
        {
            if (source == null || equipmentSource == null)
            {
                return false;
            }
            else
            {
                if (source.equipments.Contains(equipmentSource))
                {
                    return true;
                }

                return false;
            }


        }

        public bool Equals(DamageData other)
        {
           return DamageType.Equals(other.DamageType);
        }
    }
}
