using UnityEditor;
using UnityEngine;

namespace Assets.Scripts.ActorVisuals
{
    [CreateAssetMenu(menuName = "ScriptableObjects/Visualiser")]
    public class ActorVisual : ScriptableObject
    {
        public Sprite sprite;

        public VisualizePlacementType placement;

        public enum VisualizePlacementType
        {
            bodyBase,
            hair,
            headArmor,
            chesArmor,
            Arms,
            legs,
            mainHand,
            otherHand,
            bothHands,
            caps,
            facePaint,

        }
    }
}