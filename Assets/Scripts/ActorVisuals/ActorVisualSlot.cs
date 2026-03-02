using System.Collections;
using UnityEngine;

namespace Assets.Scripts.ActorVisuals
{
    public class ActorVisualSlot : MonoBehaviour
    {

        public SpriteRenderer SpriteRenderer;

        public ActorVisual visual;

        public ActorVisual default_visual;

        public ActorVisual.VisualizePlacementType placement;

        public void CreateSlot(ActorVisual defaultVisual)
        {
            default_visual = defaultVisual;
        }

        public void SetVisual(ActorVisual visual)
        {
            this.visual = visual;

            UpdateSprite();
        }

        private void UpdateSprite()
        {
            if (visual == null) 
            { 
                if (default_visual == null)
                {
                    this.gameObject.SetActive(false); 
                    return;
                }
                else
                {
                    this.gameObject.SetActive(true);
                    SpriteRenderer.sprite = default_visual.sprite;
                }
            
            }


            this.gameObject.SetActive(true);
            SpriteRenderer.sprite = visual.sprite;

            
        }
    }
}