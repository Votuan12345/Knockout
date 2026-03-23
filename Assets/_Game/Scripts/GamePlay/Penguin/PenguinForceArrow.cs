using UnityEngine;

namespace Game.Penguin
{
    public class PenguinForceArrow : MonoBehaviour
    {
        [SerializeField] private Transform arrowVisual;

        [Header("Scale Settings")]
        [SerializeField] private float minScale = 0.5f;
        [SerializeField] private float maxScale = 1.2f;

        public void UpdateScale(int tier, int minTier, int maxTier)
        {
            float t = Mathf.InverseLerp(minTier, maxTier, tier);

            float scaleZ = Mathf.Lerp(minScale, maxScale, t);

            arrowVisual.localScale = new Vector3(arrowVisual.localScale.x, arrowVisual.localScale.y, scaleZ);
        }
    }
}