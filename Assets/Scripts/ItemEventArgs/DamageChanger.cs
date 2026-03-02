using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.ItemEventArgs
{
    public class DamageChanger
    {
        public EquipmentEffect owner;

        public float ammount;

        public ChangeType type;

        public DamageChanger(EquipmentEffect owner, float ammount, ChangeType type)
        {
            this.owner = owner;
            this.ammount = ammount;
            this.type = type;
        }

        public float Change(float ammount)
        {
            if(this.type== ChangeType.Add)
            {
                return ammount + this.ammount;
            }
            else
            {
                return ammount * this.ammount;
            }
        }

        public enum ChangeType
        {
            Add, Multiply,
        }
    }
}
