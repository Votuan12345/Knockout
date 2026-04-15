using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Booster Database", fileName = "BoosterDatabase")]
public class BoosterDatabaseSO : ScriptableObject
{
    private const int DefaultUnlockCount = 3;
    private const int LevelsPerUnlock    = 5;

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
                card.unlockAtLevel = 1;
            else
                card.unlockAtLevel = ((i - DefaultUnlockCount) + 1) * LevelsPerUnlock + 1;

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
    
    public List<BoosterCardSO> GetUnlockedCards(int currentLevel)
    {
        if (_cardMap == null) Build();

        var result = new List<BoosterCardSO>();
        foreach (var card in allCards)
        {
            if (card != null && card.unlockAtLevel <= currentLevel)
                result.Add(card);
        }
        return result;
    }

    public int TotalCount => allCards.Count;

#if UNITY_EDITOR
    [Button("Rebuild & Validate")]
    private void EditorBuild()
    {
        Build();
        for (int i = 0; i < allCards.Count; i++)
        {
            var card = allCards[i];
            if (card == null) continue;
            
            string cardName = card.effect.name.EndsWith("Effect") 
                ? card.effect.name.Substring(0, card.effect.name.Length - "Effect".Length) : card.effect.name;
            
            string newName = $"{i+1}_BoosterCard_{cardName.Replace("_", "")}";
            card.name = newName;
            card.id = $"BoosterCard_{cardName.Replace("_", "")}";
            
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