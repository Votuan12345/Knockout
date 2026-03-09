using Game.Penguin;
using UnityEngine;

public class PenguinForceComponent : MonoBehaviour
{
    [SerializeField] private PenguinForceConfig config;
    [SerializeField] private PenguinForceArrow arrow;
    [SerializeField, Range(1, 9)] private int currentTier = 3;

    public int CurrentTier => currentTier;
    
    public PenguinForceArrow Arrow => arrow;
    public float CurrentForce => config.GetForce(currentTier);

    public void SetTier(int tier)
    {
        int newTier = Mathf.Clamp(tier, config.minTier, config.maxTier);
        
        if (newTier == currentTier)
            return;

        currentTier = newTier;

        UpdateArrow();
    }
    
    private void UpdateArrow()
    {
        if (arrow == null)
            return;
        
        arrow.UpdateScale(
            currentTier,
            config.minTier,
            config.maxTier
        );
    }
}