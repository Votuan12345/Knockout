using System;
using UnityEngine;

namespace Game.Penguin
{
    public class PenguinForceArrow : MonoBehaviour
    {
        [SerializeField] private Transform arrowVisual;
        
        [Header("Scale Settings")]
        [SerializeField] private float minScale = 0.5f;
        [SerializeField] private float maxScale = 1.3f;

        public void UpdateScale(int tier, int minTier, int maxTier)
        {
            if (arrowVisual == null) arrowVisual = transform;
            
            float t      = Mathf.InverseLerp(minTier, maxTier, tier);
            float scaleZ = Mathf.Lerp(minScale, maxScale, t);
            
            arrowVisual.localScale = new Vector3(
                arrowVisual.localScale.x,
                arrowVisual.localScale.y,
                scaleZ
            );
            
            arrowVisual.localPosition = new Vector3(
                arrowVisual.localPosition.x,
                arrowVisual.localPosition.y,
                scaleZ * 0.5f 
            );
        }
    }
}