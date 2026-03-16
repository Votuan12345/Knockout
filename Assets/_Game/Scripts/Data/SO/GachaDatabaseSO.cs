using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Gacha/GachaDatabase")]
public class GachaDatabaseSO : ScriptableObject
{
    [Header("Tabs")]
    public List<GachaTierSO> PenguinTiers   = new();
    public List<GachaTierSO> CharacterTiers = new();
    public List<GachaTierSO> ArrowTiers     = new();

    public List<GachaTierSO> GetTiers(GachaTabType tabType)
    {
        return tabType switch
        {
            GachaTabType.Penguin   => PenguinTiers,
            GachaTabType.Character => CharacterTiers,
            GachaTabType.Arrow     => ArrowTiers,
            _                      => new List<GachaTierSO>()
        };
    }
}