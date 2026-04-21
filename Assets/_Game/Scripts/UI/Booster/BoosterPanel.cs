using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class BoosterPanel : PopupUI
{
    [Header("References")]
    [SerializeField] private BoosterDatabaseSO database;
    [SerializeField] private ItemBoosterUI     itemPrefab;
    [SerializeField] private RectTransform     content;
    [SerializeField] private ScrollRect        scrollRect;
    [SerializeField] private Button            exitButton;

    private readonly List<ItemBoosterUI> _items = new();
    
    // =============================================
    // Init
    // =============================================

    public void Init(HomeNavigator navigator)
    {
        exitButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
            navigator.GoToMenu();
        });

        // Pre-spawn đủ item
        int total = database.TotalCount;
        while (_items.Count < total)
            SpawnItem();
    }

    private void OnEnable() => Refresh();

    // =============================================
    // Refresh
    // =============================================

    private void Refresh()
    {
        if (database == null) return;

        var allCards    = database.GetAll();
        var boosterData = DataManager.Instance.PlayerData.BoosterData;

        while (_items.Count < allCards.Count)
            SpawnItem();

        for (int i = 0; i < allCards.Count; i++)
        {
            var card      = allCards[i];
            bool unlocked = boosterData.IsUnlocked(card.id);

            _items[i].Setup(card, unlocked);
            _items[i].gameObject.SetActive(true);
        }
        
        for (int i = allCards.Count; i < _items.Count; i++)
            _items[i].gameObject.SetActive(false);

        ResetScrollAsync().Forget();
    }

    // =============================================
    // Helpers
    // =============================================

    private void SpawnItem()
    {
        var item = Instantiate(itemPrefab, content);
        _items.Add(item);
    }

    private async UniTaskVoid ResetScrollAsync()
    {
        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
        scrollRect.verticalNormalizedPosition = 1f;
    }

    // =============================================
    // PopupUI override
    // =============================================

    public override void Show(System.Action callback = null)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_popup);
        panel.SetActive(true);
        callback?.Invoke();
    }

    public override void Hide(System.Action callback = null)
    {
        panel.SetActive(false);
        callback?.Invoke();
    }
}