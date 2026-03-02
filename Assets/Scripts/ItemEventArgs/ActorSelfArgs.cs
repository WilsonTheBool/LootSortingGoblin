using System;
using System.Collections.Generic;

namespace Assets.Scripts.ItemEventArgs
{
    public class ActorSelfArgs
    {
        public BattleActor self;

        public List<ItemSelfArgsData> itemArgs;

        public event Action<Equipment, BattleActor> OnItemRemoved;

        public ActorSelfArgs(BattleActor self)
        {
            this.self = self;

            foreach(var item in self.equipments)
            {
                itemArgs.Add(new ItemSelfArgsData(item));
            }
        }

        
        public void Request_ItemRemove(Equipment item)
        {
            if (self.equipments.Contains(item))
            {
                OnItemRemoved.Invoke(item, self);
            }
        }

        public void RemoveItem(Equipment item)
        {
            foreach(var arg in itemArgs)
            {
                foreach(var damage in arg.damages)
                {
                    foreach(var effect in item.equipmentEffects)
                    {
                        damage.RemoveAllChangers(effect);
                    }
                    
                }
            }

            for(var i = 0; i < itemArgs.Count; i++)
            {
                if (itemArgs[i].self == item)
                {
                    itemArgs.RemoveAt(i);
                    return;
                }
            }
        }

        public void AddItem(Equipment item)
        {
            itemArgs.Add(new ItemSelfArgsData(item));
        }

        public List<DamageStruct> GetDisplayDamage( )
        {
            List<DamageStruct> result = new();

            foreach(var arg in itemArgs)
            {
                foreach (var damage in arg.damages)
                    AddDamageToList(damage.damageType, damage.GetDamage(DamageArgsData.ChangerLayerType.actor), in result);
            }

            return result;
        }

        private void AddDamageToList(DamageTypeData type, float damage, in List<DamageStruct> list)
        {
            bool fl = false;
            for(int i = 0; i < list.Count;i++)
            {
                if (list[i].type == type)
                {
                    list[i].damage += damage;
                    fl = true;
                   
                }
            }

            if (!fl)
            {
                list.Add(new DamageStruct(damage, type));
            }
            
        }

        public class DamageStruct
        {
            public float damage;
            public DamageTypeData type;

            public DamageStruct(float damage, DamageTypeData type)
            {
                this.damage = damage;
                this.type = type;
            }
        }

        public float GetDiaplayArmor( )
        {
            float sum = 0;  

            foreach(var arg in itemArgs)
            {
                sum += arg.armor.GetDamage(DamageArgsData.ChangerLayerType.actor);
            }

            return sum;
        }
    }
}
