using Game.Penguin;
using UnityEngine;

public class PenguinForceComponent : MonoBehaviour
{
    [SerializeField] private PenguinForceConfig config;
    [SerializeField] private PenguinForceArrow arrow;
    
    private int currentTier = -1;

    public int CurrentTier => currentTier;
    
    public PenguinForceArrow Arrow => arrow;
    public float CurrentForce => config.GetForce(currentTier);
    public int MinTier => config.minTier;
    public int HardMaxTier => config.hardMaxTier;
    public int SoftMaxTier => config.softMaxTier;
    public int MidTier => (config.softMaxTier + config.minTier) / 2;
    
    public void SetTier(int tier)
    {
        int newTier = Mathf.Clamp(tier, config.minTier, config.hardMaxTier);
        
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
            config.hardMaxTier
        );
    }
}