using Game.Penguin;
using UnityEngine;

public class PenguinForceComponent : MonoBehaviour
{
    [SerializeField] private PenguinForceConfig config;
    [SerializeField] private PenguinForceArrow arrow;
    [SerializeField] private int currentTier = 3;

    public int CurrentTier => currentTier;
    
    public PenguinForceArrow Arrow => arrow;
    public float CurrentForce => config.GetForce(currentTier);
    public int MinTier => config.minTier;
    public int MaxTier => config.maxTier;
    public int CenterTier => (config.maxTier + config.minTier) / 2;
    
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