using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapSelectUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject panel;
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
    
    private List<MapItemUI> _mapItems = new();
    private MapId           _selectedMapId;
    private float           _itemStep;
    
    private ObjectPool<MapItemUI> _mapItemPool;
    private bool _isInitialized;
    
    private Action _onExit;

    private CancellationTokenSource _cts;
    
    // =============================================
    // Init
    // =============================================

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (!_isInitialized)
        {
            if (SceneLoader.Instance != null)
            {
                SceneLoader.Instance.OnBeforeLoadScene += OnHide;
            }
            
            int mapCount = mapInfoDatabase.GetAll().Count;
            int poolSize = mapCount * (duplicateCount + 2); // +2 to ensure sufficient space for duplicates and buffers
            _mapItemPool = new ObjectPool<MapItemUI>(mapItemUIPrefab, content, poolSize);
            
            exitBtn.onClick.AddListener(() =>
            {
                _onExit?.Invoke();
                 Hide();
            });
            _isInitialized = true;
        }
    }

    // =============================================
    // Show / Hide
    // =============================================
    
    public void Show(Action onExit = null, Action callback = null)
    {
        _onExit = onExit;
        
        exitBtn.gameObject.SetActive(onExit != null);

        panel?.SetActive(true);

        int currentLevel = DataManager.Instance.PlayerData.CurrentLevel;
        levelText.SetText("Level " + currentLevel);

        var levelData  = GameManager.Instance.LevelDatabase.GetLevel(currentLevel);
        _selectedMapId = ResolveMapId(levelData);
        GameManager.Instance.SetMapId(_selectedMapId);

        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        
        SpawnAndAnimate(_cts.Token).Forget();
        callback?.Invoke();
    }
    
    public void Hide(Action callback = null)
    {
        StopTask();
        panel?.SetActive(false);
        callback?.Invoke();
    }
    
    // event 
    private void OnHide()
    {
        Hide();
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
    private async UniTaskVoid SpawnAndAnimate(CancellationToken token)
    {
        var allMaps = mapInfoDatabase.GetAll();
        
        foreach (var item in _mapItems)
        {
            if (item != null)
                _mapItemPool.Release(item);
        }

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
            var mapItem = _mapItemPool.Get();
            mapItem.transform.localScale = Vector3.one;
            mapItem.Init(info.Id, info.Thumbnail, info.Name);
            mapItem.SetSelected(false);
            _mapItems.Add(mapItem);
        }

        // ── Đợi 1 frame để Layout Group build xong ─────────────────
        await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, token);
        if (token.IsCancellationRequested) return;
        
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
        
        float targetX  = -(selectedGlobalIdx * _itemStep) + centerOffset;
        float spinEndX = targetX + spinDistance;
        float startX   = spinEndX + spinDistance;
        
        content.anchoredPosition = new Vector2(startX, content.anchoredPosition.y);
        
        await content
            .DOAnchorPosX(spinEndX, spinDuration)
            .SetLink(content.gameObject)
            .SetEase(Ease.InCubic)
            .ToUniTask(cancellationToken: token);
        
        if (token.IsCancellationRequested) return;
        
        await content
            .DOAnchorPosX(targetX, decelDuration)
            .SetEase(Ease.OutCubic)
            .SetLink(content.gameObject)
            .ToUniTask(cancellationToken: token);
        
        if (token.IsCancellationRequested) return;
        
        // ── Highlight ───────────────────────────────────────────────
        List<UniTask> tasks = new List<UniTask>();
        
        for (int i = 0; i < _mapItems.Count; i++)
        {
            bool isSelected = i == selectedGlobalIdx;
            _mapItems[i].SetSelected(isSelected);

            tasks.Add(_mapItems[i].transform
                .DOScale(isSelected ? 1.1f : 0.9f, 0.2f)
                .SetEase(Ease.OutBack)
                .SetLink(_mapItems[i].gameObject)
                .ToUniTask(cancellationToken: token));
        }
        
        await UniTask.WhenAll(tasks);
        
        if (token.IsCancellationRequested) return;
        
        // ── Delay ──────────────────────────────────────────
        await UniTask.Delay(
            TimeSpan.FromSeconds(delayBeforeLoad),
            cancellationToken: token);
        
        if (token.IsCancellationRequested) return;
        
        SceneLoader.Instance?.LoadScene(SceneId.Gameplay).Forget();
    }

    private void StopTask()
    {
        if (_cts != null)
        {
            _cts.Cancel();
            _cts.Dispose();
            _cts = null;
        }
        
        content.DOKill();

        foreach (var item in _mapItems)
        {
            if (item != null)
                item.DOKill();
        }
    }
    // =============================================
    // Destroy
    // =============================================

    protected void OnDestroy()
    {
        StopTask();
        
        _mapItems.Clear();
        if(SceneLoader.Instance != null)
            SceneLoader.Instance.OnBeforeLoadScene -= OnHide;
    }
}