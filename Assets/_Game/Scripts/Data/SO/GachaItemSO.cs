using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Gacha/GachaItem")]
public class GachaItemSO : ScriptableObject
{
    [Header("Identity")]
    [ReadOnly] public string Id;
    public string SkinName;
    public SkinType SkinType;

    [Header("Visual")]
    public Sprite Icon;
    public Sprite Background;
    
    [Header("Gacha")]
    [Range(0f, 100f)] public float Weight;
}