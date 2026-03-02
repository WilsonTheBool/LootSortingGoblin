using Assets.Scripts.ItemEventArgs;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class ItemInfoObject : InfoTextObject
    {
        public Image icon;
        public TMPro.TMP_Text itemName;

        public TMP_Text itemType;
        public TMP_Text itemSubType;
        public TMP_Text itemCostText;

        public Transform damageHolder;
        public Transform armorHolder;
        public Transform buffsHolder;
        public Transform requiermentsHolder;

        public GameObject damageLineBreak;
        public GameObject armorLineBreak;
        public GameObject buffsLineBreak;
        public GameObject requiermentsLineBreak;

        public TMP_Text damageText_prefab;
        public TMP_Text buffsText_prefab;


        protected List<InfoDamageData> damageDatas = new List<InfoDamageData>();

        protected InfoDamageData armorData = new InfoDamageData(0, null);

        protected List<InfoBuffsData> effects = new List<InfoBuffsData>();
        protected List<InfoBuffsData> requierments = new List<InfoBuffsData>();

        protected int pointsCost;

        public void AddDamage(InfoDamageData data)
        {
            foreach (var d in damageDatas)
            {
                if(d.damageType == data.damageType)
                {
                    d.Add(data);
                    return;
                }
            }

            damageDatas.Add(data);
        }

        public override void Clear()
        {
            for (int i = damageHolder.childCount - 1; i >= 0; i--)
            {
                if (!damageHolder.GetChild(i).CompareTag("IgnoreLayout"))
                    Destroy(damageHolder.GetChild(i).gameObject);
            }

            for (int i = armorHolder.childCount - 1; i >= 0; i--)
            {
                if (!armorHolder.GetChild(i).CompareTag("IgnoreLayout"))
                    Destroy(armorHolder.GetChild(i).gameObject);
            }

            for (int i = buffsHolder.childCount - 1; i >= 0; i--)
            {
                if (!buffsHolder.GetChild(i).CompareTag("IgnoreLayout"))
                    Destroy(buffsHolder.GetChild(i).gameObject);
            }

            for (int i = requiermentsHolder.childCount - 1; i >= 0; i--)
            {
                if (!requiermentsHolder.GetChild(i).CompareTag("IgnoreLayout"))
                    Destroy(requiermentsHolder.GetChild(i).gameObject);
            }

        }

        public void AddEffect(InfoBuffsData infoBuffsData)
        {
            effects.Add(infoBuffsData);
        }

        public void AddReqierment(InfoBuffsData infoBuffsData)
        {
            requierments.Add(infoBuffsData);
        }

        public void UpdateUI(ItemSelfArgsData itemArgs, ActorSelfArgs actorArgs)
        {
            itemName.text = itemArgs.self.GetNameString();
            itemName.color = data.GoldTextColor;

            icon.sprite = itemArgs.self.baseIcon;

            itemType.text = itemArgs.self.subType.ToString();
            itemType.color = data.GrayTextColor;

            itemSubType.text = itemArgs.self.placementType.ToString();
            itemSubType.color = data.GrayTextColor;

            itemCostText.text = pointsCost.ToString() + " pts.";
            itemCostText.color = data.RegularColor;

            if (damageDatas.Count > 0)
            {
                damageLineBreak.gameObject.SetActive(true);

                foreach(var d in damageDatas)
                {
                    var newText = Instantiate(damageText_prefab, damageHolder);
                    newText.text = $"<sprite={d.damageType.iconSpriteIndex}> {d.damage} {d.damageType.typeName}";
                    newText.color = d.damageType.textColor;
                }
            }
            else
            {
                damageLineBreak.gameObject.SetActive(false);
            }

            if (armorData.damage != 0)
            {
                armorLineBreak.SetActive(true);


                var newText = Instantiate(damageText_prefab, armorHolder);
                newText.text = $"<sprite={data.armorSpriteIndex}> {armorData.damage} Armor";
                newText.color = data.RegularColor;
            }
            else
            {
                armorLineBreak.SetActive(false);
            }



            if(effects.Count > 0)
            {
                effects.Sort();

                buffsLineBreak.SetActive(true);

                foreach (var d in effects)
                {
                    var newText = Instantiate(buffsText_prefab, buffsHolder);
                    newText.text = d.tagString.ToString();
                    if(d.isPositive)
                        newText.color = data.BluePositiveTextColor;
                    else
                        newText.color = data.RedNegativeTextColor;
                }
            }
            else
            {
                buffsLineBreak.SetActive(false);
            }

            if(requierments.Count > 0)
            {
                requiermentsLineBreak.SetActive(true);

                foreach (var d in requierments)
                {
                    var newText = Instantiate(buffsText_prefab, requiermentsHolder);
                    newText.text = d.tagString.ToString();
                    newText.color = data.GrayTextColor;
                }
            }
        }

        public void SetUp(ItemSelfArgsData itemArgs, ActorSelfArgs actorArgs)
        {
            effects.Clear();
            damageDatas.Clear();

            DamageArgsData.ChangerLayerType layer;

            if(actorArgs != null)
            {
                layer = DamageArgsData.ChangerLayerType.actor;
            }
            else
            {
                layer = DamageArgsData.ChangerLayerType.actor;
            }

            armorData = new InfoDamageData(itemArgs.armor.GetDamage(layer), null);


            foreach(var damage in itemArgs.damages)
            {
                AddDamage(new InfoDamageData(  damage.GetDamage(layer), damage.damageType));
            }

            foreach(var effect in itemArgs.self.equipmentEffects)
            {
                if (effect.OnBuffsCollection(itemArgs, out InfoTagString info, out bool isPositive))
                {
                    AddEffect(new InfoBuffsData(info, 0, isPositive));
                }

                if (effect.OnRequiermentsCollection(itemArgs, out InfoTagString info2))
                {
                    AddReqierment(new InfoBuffsData(info, 0, true));
                }

            }

            pointsCost = itemArgs.self.GetFullCost();
        }

        public class InfoBuffsData: IComparable<InfoBuffsData>
        {
            public InfoTagString tagString;
            public bool isPositive;
            public int oder;

            public InfoBuffsData(InfoTagString tagString, int oder, bool isPositive)
            {
                this.tagString = tagString;
                this.oder = oder;
                this.isPositive = isPositive;
            }

            public int CompareTo(InfoBuffsData other)
            {
                int result = isPositive.CompareTo(other.isPositive);

                if (result == 0)
                {

                    return oder.CompareTo(other.oder);
                }
                else
                {
                    return result;
                }
            }
        }

        public class InfoDamageData: IComparable<InfoDamageData>
        {
            public float damage;
            public DamageTypeData damageType;

            public InfoDamageData(float damage, DamageTypeData damageType)
            {
                this.damage = damage;
                this.damageType = damageType;
            }

            public void Add(InfoDamageData data)
            {
                if(data.damageType == damageType)
                {
                    damage += data.damage;
                }
            }

            public int CompareTo(InfoDamageData other)
            {
                return ((int)damageType.damageType).CompareTo((int)other.damageType.damageType);
            }
        }
    }
}