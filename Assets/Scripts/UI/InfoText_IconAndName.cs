
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UI
{
    public class InfoText_IconAndName : MonoBehaviour
    {
        [SerializeField]
        private Image image;

        [SerializeField]
        private TMPro.TMP_Text text;


        public void SetUp(Sprite icon, string displayName)
        {
            if(icon != null)
            {
                image.sprite = icon;
                image.gameObject.SetActive(true);
            }
            else
            {
                image.gameObject.SetActive(false);
            }

            text.text = displayName;
        }

 

        private class EffectNameHolder
        {
            public EffectShareData_SO data;
            public string name;
            public int count;

            public EffectNameHolder(string name, EffectShareData_SO data)
            {
                this.name = name;
                count = 1;
                this.data = data;
            }
        }
    }
}