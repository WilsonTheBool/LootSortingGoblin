
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.ActorVisuals
{
    [CreateAssetMenu(menuName = "ScriptableObjects/ActorVisualCreator")]
    public class ActorVisualizeCreator : ScriptableObject
    {
        public ActorVisual[] man_base;
        public ActorVisual[] woman_base;

        public ActorVisual[] hair_man;
        public ActorVisual[] hair_woman;

        public ActorVisual[] bodyWear_man;
        public ActorVisual[] bodyWear_woman;

        public ActorVisual[] hats_woman;
        public ActorVisual[] hatsman;

        float manChance = 0.65f;

        public ActorVisual[] GetRandomSet()
        {
            if(Random.Range(0f,1f) <= 0.65)
            {
                List<ActorVisual> result = new List<ActorVisual>(8);

                result.Add(man_base[Random.Range(0, man_base.Length)]);
                result.Add(hair_man[Random.Range(0, hair_man.Length)]);
                result.Add(hatsman[Random.Range(0, hatsman.Length)]);
                result.Add(bodyWear_man[Random.Range(0, bodyWear_man.Length)]);

                return result.ToArray();
            }
            else
            {
                List<ActorVisual> result = new List<ActorVisual>(8);

                result.Add(woman_base[Random.Range(0, woman_base.Length)]);
                result.Add(hair_woman[Random.Range(0, hair_woman.Length)]);
                result.Add(hats_woman[Random.Range(0, hats_woman.Length)]);
                result.Add(bodyWear_woman[Random.Range(0, bodyWear_woman.Length)]);

                return result.ToArray();
            }
        }

    }
}