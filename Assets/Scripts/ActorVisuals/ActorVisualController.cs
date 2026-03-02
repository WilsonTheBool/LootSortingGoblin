using System.Collections;
using UnityEngine;

namespace Assets.Scripts.ActorVisuals
{
    [RequireComponent(typeof(BattleActor))]
    public class ActorVisualController : MonoBehaviour
    {
        [SerializeField]
        ActorVisualizeCreator creator;

        [SerializeField]
        ActorVisualSlot[] slots;

        BattleActor actor;

        private void Start()
        {
            actor = GetComponent<BattleActor>();
            actor.ItemChanged.AddListener(UpdateVisualize);

            CreateVisual(creator.GetRandomSet());
        }


        public void CreateVisual(ActorVisual[] default_slots)
        {
            bool fl;
            foreach (var slot in slots)
            {
                fl = false;

                foreach(var slot2 in default_slots)
                {
                    if( slot.placement == slot2.placement)
                    {
                        slot.CreateSlot(slot2);
                        fl = true;
                        break;
                    }
                }

                if (!fl)
                {
                    slot.CreateSlot(null);
                }
            }

            UpdateVisualize();
        }

        public void UpdateVisualize()
        {
            bool fl;
            foreach (var slot in slots)
            {

                fl = false;
                foreach (var item in actor.equipments)
                {
                
                    if(item.visual!=null && slot.placement == item.visual.placement)
                    {
                        slot.SetVisual(item.visual);
                        fl = true;
                        break;
                    }
                }

                if (!fl)
                {
                    slot.SetVisual(null);
                }
            }
        }

        
    }
}