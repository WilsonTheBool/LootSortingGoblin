using System.Collections;
using UnityEngine;

namespace Assets.Scripts.ItemHeap
{
    public class ItemHeapData : MonoBehaviour
    {
        public int currentPoints;

        public int totalPointsDay;

        public int minDailyItemCount;

        public int maxDailyItemCount;

        public int choicesCount = 2;

        public int maxItemTier;

        public int maxEffectTier;

        public int maxEffectCount;

        public ItemHeapData CreateCopy(Transform owner = null)
        {
            if(owner == null)
            {
                return Instantiate(this);
            }
            else
            {
                return Instantiate(this, owner);
            }
        }
    }
}