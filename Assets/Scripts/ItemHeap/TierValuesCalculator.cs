using UnityEditor;

using UnityEngine;

namespace Assets.Scripts.ItemHeap
{
    [CreateAssetMenu(menuName = "ScriptableObjects/TierValueCalculator")]
    public class TierValuesCalculator : ScriptableObject, System.IComparable<TierValuesCalculator>
    {
        [SerializeField] int StartValue;
        [SerializeField] int increcePerTIer;
        [SerializeField]    public int startTier = 0;
        [SerializeField] float CostPerValue = 1f;


        public class TierValuesData
        {
            public int tier;
            public int value;
            public int cost;

            public TierValuesData(int tier, int value, int cost)
            {
                this.tier = tier;
                this.value = value;
                this.cost = cost;
            }
        }

        public bool CanGetTier(int tier)
        {
            return tier >= startTier;
        }

        public TierValuesData GetRandomized(int Tier)
        {
            int RandomTier = Tier + 1 - startTier;
            int RandomValue = SeededRandom.GetNext(StartValue * RandomTier, StartValue * (RandomTier + 1) - 1);

            var data = new TierValuesData(RandomTier, RandomValue, Mathf.RoundToInt(CostPerValue * RandomValue));

            return data;

        }

        public TierValuesData GetRandomized(int minTier, int maxTier)
        {
            int RandomTier = SeededRandom.GetNext(minTier + 1, maxTier + 1);
            int RandomValue = SeededRandom.GetNext(StartValue * RandomTier, StartValue * (RandomTier + 1) - 1);

            var data = new TierValuesData(RandomTier, RandomValue, Mathf.RoundToInt(CostPerValue * RandomValue));

            return data;
             
        }

        public int CompareTo(TierValuesCalculator other)
        {
            return startTier.CompareTo(other.startTier);
        }
    }
}