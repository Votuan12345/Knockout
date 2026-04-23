using UnityEngine;

[CreateAssetMenu(menuName = "Game/Penguin/PenguinForceConfig")]
public class PenguinForceConfig : ScriptableObject
{
    public int minTier = 1;
    public int softMaxTier = 10;
    public int hardMaxTier = 15;
    public float baseForce = 5.5f;

    public float tierMultiplier = 1.2f;

    public float GetForce(int tier)
    {
        tier = Mathf.Clamp(tier, minTier, hardMaxTier);

        return baseForce * Mathf.Pow(tierMultiplier, tier - 1);
    }
}