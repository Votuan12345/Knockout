using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Booster Database", fileName = "BoosterDatabase")]
public class BoosterDatabaseSO : ScriptableObject
{
    private const int DefaultUnlockCount = 5;
    private const int WinsPerUnlock = 3;

    [SerializeField] private List<BoosterCardSO> allCards = new();

    private Dictionary<string, BoosterCardSO> _cardMap;

    private void OnEnable() => Build();

    public void Build()
    {
        _cardMap = new Dictionary<string, BoosterCardSO>();

        for (int i = 0; i < allCards.Count; i++)
        {
            var card = allCards[i];
            if (card == null) continue;
            
            if (i < DefaultUnlockCount)
                card.unlockAfterWins = 0;
            else
                card.unlockAfterWins = ((i - DefaultUnlockCount) + 1) * WinsPerUnlock;

            if (_cardMap.ContainsKey(card.id))
            {
                Debug.LogError($"[BoosterDatabaseSO] Duplicate id: {card.id}", card);
                continue;
            }

            _cardMap[card.id] = card;
        }
    }

    public BoosterCardSO GetCard(string id)
    {
        if (_cardMap == null) Build();
        _cardMap.TryGetValue(id, out var card);
        return card;
    }

    public IReadOnlyList<BoosterCardSO> GetAll() => allCards;
    
    public List<BoosterCardSO> GetUnlockedCards(int totalWins)
    {
        if (_cardMap == null) Build();

        var result = new List<BoosterCardSO>();
        foreach (var card in allCards)
            if (card != null && card.unlockAfterWins <= totalWins)
                result.Add(card);

        return result;
    }

    public List<BoosterCardSO> GetAllUnlockedCards()
    {
        if (_cardMap == null) Build();

        var result = new List<BoosterCardSO>();
        foreach (var card in allCards)
            result.Add(card);

        return result;
    }

    // Card next unlock
    public BoosterCardSO GetNextLockedCard(BoosterRuntimeData runtimeData)
    {
        foreach (var card in allCards)
        {
            if (card != null && !runtimeData.IsUnlocked(card.id))
                return card;
        }
        return null; 
    }
    
    public (BoosterCardSO justUnlocked, BoosterCardSO nextLocked) GetUnlockInfo(
        BoosterRuntimeData runtimeData)
    {
        BoosterCardSO lastUnlocked = null;
        BoosterCardSO nextLocked   = null;

        foreach (var card in allCards)
        {
            if (card == null) continue;

            if (runtimeData.IsUnlocked(card.id))
            {
                lastUnlocked = card;
            }
            else
            {
                nextLocked = card;
                break;
            }
        }

        return (lastUnlocked, nextLocked);
    }
    
    // Moc unlock
    public int GetWinsPerUnlock() => WinsPerUnlock;
    
    public int TotalCount => allCards.Count;
    public BoosterCardSO GetCardLast() => allCards[allCards.Count - 1];

#if UNITY_EDITOR
    [Button("Rebuild & Validate")]
    private void EditorBuild()
    {
        Build();
        for (int i = 0; i < allCards.Count; i++)
        {
            var card = allCards[i];
            if (card == null) continue;

            string cardName = card.effect != null && card.effect.name.EndsWith("Effect")
                ? card.effect.name[..^"Effect".Length]
                : (card.effect != null ? card.effect.name : $"Card{i + 1}");

            string newName = $"{i + 1}_BoosterCard_{cardName.Replace("_", "")}";
            card.name   = newName;
            card.id     = $"BoosterCard_{cardName.Replace("_", "")}";
            card.cardName = cardName.Replace("_", " ");

            string path = UnityEditor.AssetDatabase.GetAssetPath(card);
            UnityEditor.AssetDatabase.RenameAsset(path, newName);
            UnityEditor.EditorUtility.SetDirty(card);
        }
        UnityEditor.AssetDatabase.SaveAssets();
        Debug.Log("[BoosterDatabaseSO] Done.");
    }
#endif
}