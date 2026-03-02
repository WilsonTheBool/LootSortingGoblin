using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.UI
{
    [CreateAssetMenu(menuName = "ScriptableObjects/InfoText/InfoTextShareData")]
    public class InfoTextShareData : ScriptableObject
    {
        [SerializeField]
        public TMP_Text regularText_prefab;

        [SerializeField]
        public TMP_Text smallText_prefab;

        [SerializeField]
        public GameObject emptySection_prefab;

        public GameObject Line_prefab;

        [SerializeField]
        public GameObject LineBreaker_prefab;

        [SerializeField]
        public GameObject LineBreaker_Large_prefab;

        [SerializeField]
        public InfoText_IconAndName IconAndName_prefab;

        public Color BluePositiveTextColor;

        public Color RedNegativeTextColor;

        public Color RegularColor;

        public Color GoldTextColor;

        public Color GrayTextColor;

        public int armorSpriteIndex;

        [SerializeField]
        private List<DamageTypeSpriteId> spriteIds = new();

        public int GetSpriteID(DamageTypeData type)
        {
            foreach (DamageTypeSpriteId id in spriteIds)
            {
                if(id.DamageTypeData == type)
                {
                    return id.index;
                }
            }

            return -1;
        }

        public class DamageTypeSpriteId
        {
            public DamageTypeData DamageTypeData;
            public int index;
        }
    }
}