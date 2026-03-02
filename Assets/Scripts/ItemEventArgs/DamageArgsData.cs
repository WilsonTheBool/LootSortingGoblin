using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assets.Scripts.ItemEventArgs
{
    public class DamageArgsData
    {
        public readonly float baseDamage;

        private float damage;
        private float Damage { 
            
             get 
            {
               
                return damage;
            } 
            set
            {
                damage = value;
            }
        }

        public DamageTypeData damageType;

        private List<DamageChanger> addChangers = new();
        private List<DamageChanger> multChangers = new();

        private List<DamageChanger> actor_addChangers = new();
        private List<DamageChanger> actor_multChangers = new();

        private List<DamageChanger> party_addChangers = new();
        private List<DamageChanger> party_multChangers = new();

        private bool needRecalc;

        public enum ChangerLayerType
        {
            item, actor, party
        }

        public DamageArgsData(float baseDamage, DamageTypeData type)
        {
            this.baseDamage = baseDamage;
            this.damageType = type;

            needRecalc = true;

            addChangers = new List<DamageChanger>();
            multChangers = new List<DamageChanger>();
        }

        public void RemoveAllChangers(EquipmentEffect owner)
        {
            if (owner.UseOnItemCollection)
            {
                for(int i = 0; i < addChangers.Count; i++)
                {
                    if (addChangers[i].owner == owner)
                    {
                        addChangers.RemoveAt(i);
                        i--;
                    }
                }

                for (int i = 0; i < multChangers.Count; i++)
                {
                    if (multChangers[i].owner == owner)
                    {
                        multChangers.RemoveAt(i);
                        i--;
                    }
                }
            }

            if (owner.UseOnActorCollection)
            {
                for (int i = 0; i < actor_addChangers.Count; i++)
                {
                    if (actor_addChangers[i].owner == owner)
                    {
                        actor_addChangers.RemoveAt(i);
                        i--;
                    }
                }

                for (int i = 0; i < actor_multChangers.Count; i++)
                {
                    if (actor_multChangers[i].owner == owner)
                    {
                        actor_multChangers.RemoveAt(i);
                        i--;
                    }
                }
            }

            if (owner.UseOnBattleCollection)
            {
                for (int i = 0; i < party_addChangers.Count; i++)
                {
                    if (party_addChangers[i].owner == owner)
                    {
                        party_addChangers.RemoveAt(i);
                        i--;
                    }
                }

                for (int i = 0; i < party_multChangers.Count; i++)
                {
                    if (party_multChangers[i].owner == owner)
                    {
                        party_multChangers.RemoveAt(i);
                        i--;
                    }
                }
            }

        }

        public void AddChanger(DamageChanger changer, ChangerLayerType type)
        {
            if (changer == null) return;

            switch (type)
            {
                case ChangerLayerType.item:
                    {
                        if (changer.type == DamageChanger.ChangeType.Add)
                        {
                            if (addChangers == null) addChangers = new List<DamageChanger>();

                            addChangers.Add(changer);
                        }
                        else if (changer.type == DamageChanger.ChangeType.Multiply)
                        {
                            if (multChangers == null) multChangers = new List<DamageChanger>();

                            multChangers.Add(changer);
                        }
                        break;
                    }
                case ChangerLayerType.actor:
                    {
                        if (changer.type == DamageChanger.ChangeType.Add)
                        {
                            if (actor_addChangers == null) actor_addChangers = new List<DamageChanger>();

                            actor_addChangers.Add(changer);
                        }
                        else if (changer.type == DamageChanger.ChangeType.Multiply)
                        {
                            if (actor_multChangers == null) actor_multChangers = new List<DamageChanger>();

                            actor_multChangers.Add(changer);
                        }
                        break;
                    }
                case ChangerLayerType.party:
                    {
                        if (changer.type == DamageChanger.ChangeType.Add)
                        {
                            if (party_addChangers == null) party_addChangers = new List<DamageChanger>();

                            party_addChangers.Add(changer);
                        }
                        else if (changer.type == DamageChanger.ChangeType.Multiply)
                        {
                            if (party_multChangers == null) party_multChangers = new List<DamageChanger>();

                            party_multChangers.Add(changer);
                        }
                        break;
                    }
            }
            

            

            needRecalc = true;
        }

        public float GetDamage(ChangerLayerType layer)
        {
            var result = baseDamage;

            switch (layer)
            {
                case ChangerLayerType.item:
                    {
                        foreach (var add in addChangers)
                        {
                            result = add.Change(result);
                        }

                        foreach (var mult in multChangers)
                        {
                            result = mult.Change(result);
                        }

                        break;
                    }
                case ChangerLayerType.actor:
                    {
                        
                        foreach (var add in addChangers)
                        {
                            result = add.Change(result);
                        }

                        foreach (var mult in multChangers)
                        {
                            result = mult.Change(result);
                        }

                        foreach (var add in actor_addChangers)
                        {
                            result = add.Change(result);
                        }

                        foreach (var mult in actor_multChangers)
                        {
                            result = mult.Change(result);
                        }

                        break;
                    }
                case ChangerLayerType.party:
                    {

                        foreach (var add in addChangers)
                        {
                            result = add.Change(result);
                        }

                        foreach (var mult in multChangers)
                        {
                            result = mult.Change(result);
                        }

                        foreach (var add in actor_addChangers)
                        {
                            result = add.Change(result);
                        }

                        foreach (var mult in actor_multChangers)
                        {
                            result = mult.Change(result);
                        }

                        foreach (var add in party_addChangers)
                        {
                            result = add.Change(result);
                        }

                        foreach (var mult in party_multChangers)
                        {
                            result = mult.Change(result);
                        }

                        break;
                    }
            }



            return result;
        }


    }
}
