using System.Collections;
using UnityEngine;

namespace Assets.Scripts.Battle.BattleWheel
{
    public class BattleWheelSection : MonoBehaviour
    {
        public SectionType sectionType;

        public bool isPositive;

        public SpriteRenderer SpriteRenderer;
        public SpriteRenderer SpriteRenderer2;

        public Color mainColor;
        public Color secondaryColor;

        public GameObject iconPrefab;

        public float secondColorAngleOffset = 5f;

        MaterialPropertyBlock block;
        MaterialPropertyBlock block2;
        int startAnglePropertyName;
        int fillAnglePropertyName;
        int colorPropertyName;

        int startAnglePropertyName2;
        int fillAnglePropertyName2;
        int colorPropertyName2;

        private void Awake()
        {
            block = new MaterialPropertyBlock();

            block2 = new MaterialPropertyBlock();

            startAnglePropertyName = SpriteRenderer.material.shader.GetPropertyNameId(
                SpriteRenderer.material.shader.FindPropertyIndex("_StartAngle"));
            fillAnglePropertyName = SpriteRenderer.material.shader.GetPropertyNameId(
                SpriteRenderer.material.shader.FindPropertyIndex("_FillAngle"));
            colorPropertyName = SpriteRenderer.material.shader.GetPropertyNameId(
            SpriteRenderer.material.shader.FindPropertyIndex("_BaseColor"));


            startAnglePropertyName2 = SpriteRenderer.material.shader.GetPropertyNameId(
            SpriteRenderer2.material.shader.FindPropertyIndex("_StartAngle"));
            fillAnglePropertyName2 = SpriteRenderer2.material.shader.GetPropertyNameId(
                SpriteRenderer2.material.shader.FindPropertyIndex("_FillAngle"));
            colorPropertyName2 = SpriteRenderer.material.shader.GetPropertyNameId(
            SpriteRenderer2.material.shader.FindPropertyIndex("_BaseColor"));

        }

        private void Start()
        {
            Create(0, 90, 0, true);
        }

        public void DestroyThis()
        {
            Destroy(this.gameObject);
        }

       

        public void Create(float startAngle, float fillAngle, int index, bool createInstant = false)
        {
            startAngle += 90;

            if (createInstant)
            {
                block.SetFloat(startAnglePropertyName, startAngle);
                block.SetFloat(fillAnglePropertyName, fillAngle);
                block.SetColor(colorPropertyName, mainColor);
                SpriteRenderer.SetPropertyBlock(block);

                block2.SetFloat(startAnglePropertyName2, startAngle + fillAngle - secondColorAngleOffset);
                block2.SetFloat(fillAnglePropertyName2, secondColorAngleOffset);
                block2.SetColor(colorPropertyName2, secondaryColor);
                SpriteRenderer2.SetPropertyBlock(block2);
            }

        }

        public void UpdateSection(float startAngle, float fillAngle, int index, bool updateInstant = false)
        {

            if (updateInstant)
            {
                block.SetFloat(startAnglePropertyName, startAngle);
                block.SetFloat(fillAnglePropertyName, fillAngle);
                SpriteRenderer.SetPropertyBlock(block);

                block2.SetFloat(startAnglePropertyName2, startAngle + fillAngle - secondColorAngleOffset);
                block2.SetFloat(fillAnglePropertyName2, secondColorAngleOffset);
                SpriteRenderer2.SetPropertyBlock(block2);
            }

        }

        public enum SectionType
        {
            Attack,
            Defence,
            Survive,
        }
    }
}