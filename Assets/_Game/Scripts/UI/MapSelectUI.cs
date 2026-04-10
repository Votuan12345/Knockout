using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapSelectUI : PopupUI
{
    [Header("References")]
    [SerializeField] private MapInfoDatabaseSO    mapInfoDatabase;
    [SerializeField] private MapItemUI            mapItemUIPrefab;
    [SerializeField] private RectTransform        content;
    [SerializeField] private RectTransform        viewport;
    [SerializeField] private GridLayoutGroup layoutGroup;
    [SerializeField] private Button               exitBtn;
    [SerializeField] private TextMeshProUGUI      levelText;

    [Header("Scroll Settings")]
    [SerializeField] private float spinDuration    = 0.8f;
    [SerializeField] private float decelDuration   = 0.7f;
    [SerializeField] private float delayBeforeLoad = 2f;
    [SerializeField] private int   duplicateCount  = 3;

    private HomeNavigator   _homeNavigator;
    private List<MapItemUI> _mapItems = new();
    private MapId           _selectedMapId;
    private float           _itemStep;

    // =============================================
    // Init
    // =============================================

    private void Start()
    {
        exitBtn.onClick.AddListener(() => _homeNavigator.GoToMenu());
    }

    public void Init(HomeNavigator homeNavigator)
    {
        _homeNavigator = homeNavigator;
    }

    // =============================================
    // Show / Hide
    // =============================================
    
    public override void Show(Action callback = null)
    {
        panel?.SetActive(true);

        int currentLevel = DataManager.Instance.PlayerData.CurrentLevel;
        levelText.SetText("Level " + currentLevel);

        var levelData  = GameManager.Instance.LevelDatabase.GetLevel(currentLevel);
        _selectedMapId = ResolveMapId(levelData);
        GameManager.Instance.SetMapId(_selectedMapId);

        SpawnAndAnimate().Forget();
        callback?.Invoke();
    }

    public override void Hide(Action callback = null)
    {
        panel?.SetActive(false);
        callback?.Invoke();
    }

    // =============================================
    // Resolve map
    // =============================================

    private MapId ResolveMapId(LevelDataSO levelData)
    {
        if (levelData == null) return default;
        if (!levelData.randomMap) return levelData.fixedMapId;

        var values = (MapId[])System.Enum.GetValues(typeof(MapId));
        return values[UnityEngine.Random.Range(0, values.Length)];
    }

    // =============================================
    // Spawn + Animate
    // =============================================

    [Button("Test Animate")]
    private async UniTaskVoid SpawnAndAnimate()
    {
        var token   = this.GetCancellationTokenOnDestroy();
        var allMaps = mapInfoDatabase.GetAll();

        // ── Clear cũ ───────────────────────────────
        foreach (var item in _mapItems)
            if (item != null) Destroy(item.gameObject);
        _mapItems.Clear();

        // ── Spawn: [duplicate x N] + [list thật] + [buffer x1] ─────
        int realStartIndex = allMaps.Count * duplicateCount;

        var spawnList = new List<MapInfoSO>();
        for (int d = 0; d < duplicateCount; d++)
            spawnList.AddRange(allMaps);
        spawnList.AddRange(allMaps); 
        spawnList.AddRange(allMaps); 

        for (int i = 0; i < spawnList.Count; i++)
        {
            var info    = spawnList[i];
            var mapItem = Instantiate(mapItemUIPrefab, content);
            mapItem.Init(info.Id, info.Thumbnail, info.Name);
            mapItem.SetSelected(false);
            _mapItems.Add(mapItem);
        }

        // ── Đợi 1 frame để Layout Group build xong ─────────────────
        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, token);

        // ── Lấy itemStep từ Layout Group sau khi build ──────────────
        float itemWidth = layoutGroup.cellSize.x;
        float spacing   = layoutGroup.spacing.x;
        _itemStep = itemWidth + spacing;

        // ── Tính centerOffset và targetX ────────────────────────────
        float viewportWidth  = viewport.rect.width;
        float centerOffset   = viewportWidth / 2f - itemWidth / 2f;

        int selectedLocalIdx = 0;
        for (int i = 0; i < allMaps.Count; i++)
        {
            if (allMaps[i].Id == _selectedMapId) { selectedLocalIdx = i; break; }
        }

        int   selectedGlobalIdx = realStartIndex + selectedLocalIdx;

        float spinDistance = allMaps.Count * _itemStep * 1.5f;
        
        //float spinDistance = duplicateCount * allMaps.Count * _itemStep;
        float targetX  = -(selectedGlobalIdx * _itemStep) + centerOffset;
        float spinEndX = targetX + spinDistance;
        float startX   = spinEndX + spinDistance;
        
        content.anchoredPosition = new Vector2(startX, content.anchoredPosition.y);
        
        await content
            .DOAnchorPosX(spinEndX, spinDuration)
            .SetEase(Ease.InCubic)
            .ToUniTask(cancellationToken: token);
        
        await content
            .DOAnchorPosX(targetX, decelDuration)
            .SetEase(Ease.OutCubic)
            .ToUniTask(cancellationToken: token);

        // ── Highlight ───────────────────────────────────────────────
        for (int i = 0; i < _mapItems.Count; i++)
        {
            bool isSelected = i == selectedGlobalIdx;
            _mapItems[i].SetSelected(isSelected);

            _mapItems[i].transform
                .DOScale(isSelected ? 1.1f : 0.9f, 0.2f)
                .SetEase(Ease.OutBack)
                .SetLink(_mapItems[i].gameObject);
        }

        // ── Delay ──────────────────────────────────────────
        await UniTask.Delay(
            TimeSpan.FromSeconds(delayBeforeLoad),
            cancellationToken: token);

        SceneLoader.Instance?.LoadScene(SceneId.Gameplay).Forget();
    }

    // =============================================
    // Destroy
    // =============================================

    protected override void OnDestroy()
    {
        base.OnDestroy();
        content.DOKill();
        _mapItems.Clear();
    }
}