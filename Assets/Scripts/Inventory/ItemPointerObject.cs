using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Assets.Scripts.Inventory
{
    public class ItemPointerObject : MonoBehaviour
    {
        [SerializeField]
        private Image icon;

        [SerializeField]
        GameObject redBg;

        [SerializeField]
        Color transparentColor;

        Color cachedColor;

        [SerializeField]
        RectTransform rectTransform;

        private void Start()
        {
            cachedColor = icon.color;
        }

        public void SetIcon(Sprite sprite)
        {
            if (icon == null) return;

            if(sprite == null)
            {
                icon.gameObject.SetActive(false);
            }
            else
            {
                icon.sprite = sprite;
                icon.gameObject.SetActive(true);
            } 
        }

        public void SetTransparent(bool isTransparent)
        {
            if (isTransparent)
            {
                icon.color= transparentColor;
            }
            else
            {
                icon.color = cachedColor;
            }
        }

        void Update()
        {
            rectTransform.position = Mouse.current.position.value;
        }
    }
}