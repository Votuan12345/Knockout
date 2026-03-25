using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using Random = Unity.Mathematics.Random;
using UnityEngine.UI;

    public class MatchmakingUI : PopupUI
{
    [Header("Slots")]
    [SerializeField] private PlayerSlotUI[] playerSlots; 

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI findingText; 
    [SerializeField] private List<Sprite> iconAvatar;
    
    [Header("Config")]
    [SerializeField] private float minDelay = 0.3f;
    [SerializeField] private float maxDelay = 1.2f;
    
    private HomeNavigator _navigator;
    private CancellationTokenSource _cts;
    private readonly List<int> randomOrder = new  List<int>();
    private int totalPlayers;

    public void Init(HomeNavigator navigator)
    {
        _navigator = navigator;
        totalPlayers = playerSlots.Length;
    }

    [Button("Test")]
    public override void Show(Action callback = null)
    {
        panel.SetActive(true);
        StartMatchmaking();
    }

    public override void Hide(Action callback = null)
    {
        panel.SetActive(false);
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    // =============================================
    // Matchmaking
    // =============================================

    private void StartMatchmaking()
    {
        foreach (var slot in playerSlots)
        {
            slot.Reset();
            slot.SetAvartar(iconAvatar[UnityEngine.Random.Range(0, iconAvatar.Count)]);
        }

        UpdateText(0);

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        
        var soundCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
        RunMatchmaking(_cts.Token, soundCts).Forget();
    }

    private async UniTaskVoid RunMatchmaking(CancellationToken token, CancellationTokenSource soundCts)
    {
        PlaySfx(soundCts.Token).Forget();
        
        playerSlots[0].SetFound();
        UpdateText(1);
        
        randomOrder.Clear();
        for (int i = 1; i < totalPlayers; i++)
            randomOrder.Add(i);

        // Shuffle Fisher-Yates
        for (int i = randomOrder.Count - 1; i > 0; i--)
        {
            int rand = UnityEngine.Random.Range(0, i + 1);
            (randomOrder[i], randomOrder[rand]) = (randomOrder[rand], randomOrder[i]);
        }

        int foundCount = 1;
        foreach (int index in randomOrder)
        {
            float delay = UnityEngine.Random.Range(minDelay, maxDelay);
            await UniTask.Delay(
                System.TimeSpan.FromSeconds(delay),
                cancellationToken: token
            );

            playerSlots[index].SetFound();
            UpdateText(++foundCount);
        }
        
        soundCts?.Cancel();
        soundCts?.Dispose();
        
        await UniTask.Delay(500, cancellationToken: token);

        SceneLoader.Instance.LoadScene(SceneId.Gameplay).Forget();
    }

    private async UniTask PlaySfx(CancellationToken token)
    {
        int currentSfx = -1;
        
        while (!token.IsCancellationRequested)
        {
            try
            {
                var clip = AudioManager.Instance.sfx_MatchFound;
                AudioManager.Instance.PlaySFX(clip);
                currentSfx = AudioManager.Instance.CurrentSfxIndex;

                int delayMs = Mathf.CeilToInt(clip.length * 1000f);
                await UniTask.Delay(delayMs, ignoreTimeScale: true, cancellationToken: token);
            }
            catch (OperationCanceledException)
            {
                AudioManager.Instance.StopSfx(currentSfx);
                break;
            }
        }
    }
    
    private void UpdateText(int found)
    {
        findingText.SetText(ZString.Concat("Finding... ", found, "/", totalPlayers));
    }

    private void OnDisable()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }

    [Button("Find Player Slots")]
    private void FindPlayerSlots()
    {
        playerSlots = GetComponentsInChildren<PlayerSlotUI>();
    }
}