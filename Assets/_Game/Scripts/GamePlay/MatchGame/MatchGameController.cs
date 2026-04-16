using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Firebase.Analytics;
using Game.Penguin;
using Game.Player;
using Sirenix.OdinInspector;
using UnityEngine;

public class MatchGameController : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private CharacterPhase characterPhase;
    [SerializeField] private PenguinPhase penguinPhase;
    [SerializeField, ReadOnly] private ArenaController arena;
    [SerializeField] private MatchResultChecker resultChecker;
    [SerializeField] private ArenaShrinkSystem arenaShrinkSystem;
    [SerializeField] private GameObject playerCharacter;
    [SerializeField] private List<GameObject> npcCharacters;
    [SerializeField] private PenguinPhaseTutorial penguinPhaseTutorial;
    [SerializeField] private BoosterExecutor boosterExecutor;
    
    [Header("Revive")] 
    [SerializeField] private int maxReviveCount = 1;

    private CancellationTokenSource _cts;
    private CancellationTokenSource _turnCts;
    private UniTaskCompletionSource _reviveDecisionSource;
    
    private Vector3 playerStartPosition;
    private MatchResult _pendingResult = MatchResult.None;
    private bool _isReviving = false;
    private int _reviveCount = 0;
    
    [ShowInInspector, ReadOnly]
    private int _turn = 0;
    
    [ShowInInspector, ReadOnly]
    private int _turnTakeSnapshot = 0;
    
    // npc character Active
    private readonly List<GameObject> _activeNpcCharacters = new List<GameObject>();
    
    // Penguin snapshots
    private IReadOnlyList<PenguinNpcController> _npcs;
    private PenguinPlayerController             _penguinPlayer;
    private PenguinSnapshot[]                   _npcSnapshots;
    private PenguinSnapshot                     _playerSnapshot;
    
    private bool _isNextLevel;
    
    public event Action OnTakeSnapshot;
    public event Action OnRevive; // Revive
    public event Action OnRestartGame;
    
    public MatchResult Result => _pendingResult;
    public ArenaController Arena => arena;

    private void Start()
    {
        // set pos banner
        if(ManagerAds.ins != null)
            ManagerAds.ins.SetTopLeftPos();
    }

    public void Initialize(ArenaController arena, IReadOnlyList<PenguinNpcController> penguinNpcs,
        PenguinPlayerController penguinPlayerController)
    {
        _isNextLevel = false;
        this._npcs = penguinNpcs;
        this._penguinPlayer = penguinPlayerController;
        _npcSnapshots  = new PenguinSnapshot[penguinNpcs.Count];
        
        this.arena = arena;
        this.arena.Init(this, arenaShrinkSystem, penguinNpcs, penguinPlayerController);
        boosterExecutor.Init(new BoosterContext
        {
            Player = penguinPlayerController,
            Npcs = penguinNpcs,
            Arena = arena,
            ShrinkSystem = arenaShrinkSystem
        }, penguinPlayerController);
        
        penguinPhase.Init(penguinNpcs, penguinPlayerController, penguinPhaseTutorial, boosterExecutor);
        resultChecker.Init(this, penguinNpcs, penguinPlayerController);
        
        // Event
        resultChecker.OnResultChanged += OnResultChanged;
        arenaShrinkSystem.OnShrinkStart += OnShrinkStart;
        arenaShrinkSystem.OnShrinkEnd += OnShrinkEnd;
        
        foreach (var penguinNpcController in penguinNpcs)
        {
            penguinNpcController.Init();
        }

        penguinPlayerController.Init();

        playerStartPosition = playerCharacter.transform.position;

        int npcCount = GameManager.Instance.GetPlayerCountByCurrentLevel() - 1;
        npcCount = Mathf.Clamp(npcCount, 0, npcCharacters.Count);
        
        for (int i = 0; i < npcCharacters.Count; i++)
        {
            if(i < npcCount)
            {
                _activeNpcCharacters.Add(npcCharacters[i]);
            }
            else
            {
                npcCharacters[i].SetActive(false);
            }
        }
    }

    private void OnResultChanged(MatchResult result)
    {
        if (_pendingResult != MatchResult.None) return;
        
        GameplayUIManager.Instance.InGameUI.StopCountDown();
        
        switch (result)
        {
            case MatchResult.PlayerLose:
                if (_reviveCount < maxReviveCount)
                {
                    _turnCts?.Cancel();
                    _reviveDecisionSource = new UniTaskCompletionSource();
                    _pendingResult = MatchResult.PlayerRevive;
                    ShowRevive(_cts.Token).Forget();
                }
                else
                {
                    if (!DataManager.Instance.PlayerData.IsTutorial)
                    {
                        penguinPhaseTutorial.EndTutorial();
                    }
                    
                    _pendingResult = result;
                    _turnCts?.Cancel();
                    _cts?.Cancel();
                }
                break;
            
            case MatchResult.PlayerWin:
                _pendingResult = result;
                
                // Update data 
                if (!_isNextLevel)
                {
                    _isNextLevel = true;    
                    DataManager.Instance.PlayerData.NextLevel();
                    DataManager.Instance.SyncBoosterOnLevelUp();
                }

                if (!DataManager.Instance.PlayerData.IsTutorial)
                {
                    penguinPhaseTutorial.EndTutorial();
                }
                
                _turnCts?.Cancel();
                _cts?.Cancel();
                break;
        }
    }

    public void StartGame()
    {
        SetupBeforeStartGame();
        StartMatch();
    }

    public void SetupBeforeStartGame()
    {
        GameplayManager.Instance.CameraSwitcher.SwitchToCameraCharacter();
        GameplayUIManager.Instance.BoosterSelectionUI.ResetForNewMatch();

        boosterExecutor.OnReset();
        
        if(!playerCharacter.activeSelf) playerCharacter.SetActive(true);

        foreach (var npc in _activeNpcCharacters)
        {
            if(!npc.activeSelf) npc.SetActive(true);
        }
        
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource(); 
    }

    public void StartMatch()
    {
        if (!_isNextLevel)
        {
            var currentLevel = DataManager.Instance.PlayerData.CurrentLevel;
            GameLogger.Log("Start Level " + currentLevel);
            FirebaseAnalytics.LogEvent("start_level_" + currentLevel);
        }
        
        RunMatchLoop(_cts.Token).Forget();
    }
    
    private async UniTaskVoid RunMatchLoop(CancellationToken matchToken)
    {
        _pendingResult = MatchResult.None;
        _isReviving = false;
        _reviveCount = 0;
        _turn = 0;
        _turnTakeSnapshot = 0;

        arenaShrinkSystem.Restart();
        OnRestartGame?.Invoke();
        
        await penguinPhase.DisablePenguins();

        await characterPhase.Run(matchToken);

        // disable character
        playerCharacter.SetActive(false);
        
        if (playerCharacter.transform.position != playerStartPosition)
        {
            playerCharacter.transform.position = playerStartPosition;
        }
        
        foreach (var npc in _activeNpcCharacters)
        {
            if(npc.activeSelf) npc.SetActive(false);
        }
        
        penguinPhase.EnablePenguins();

        while (true)
        {
            _turn++;
            
            _turnCts?.Dispose();
            _turnCts = CancellationTokenSource.CreateLinkedTokenSource(matchToken);
            
            try
            {
                // Snapshot in new round
                SnapshotTask(_turnCts.Token).Forget();
                
                await penguinPhase.RunTurn(_turn, _turnCts.Token);

                if (!DataManager.Instance.PlayerData.IsTutorial)
                {
                    GameplayUIManager.Instance.TutorialUI.ShowBlinkEffect(true);
                    GameplayUIManager.Instance.TutorialUI.ShowTextObject(true);
                    await UniTask.Delay(2000, cancellationToken: _turnCts.Token);
                }
                
                await arena.OnTurnEnd(_turn, _turnCts.Token);
                await UniTask.Delay(1000, cancellationToken: _turnCts.Token);
                
                if (AdsCountDownManager.Instance != null && ManagerAds.ins != null && ManagerAds.ins.isShowInterEndTurn)
                {
                    AdsCountDownManager.Instance.ShowInterAds("End Turn");
                }
            }
            catch (System.OperationCanceledException)
            {
                // Match cancel → game over
                if (matchToken.IsCancellationRequested) break;

                if (_reviveDecisionSource != null)
                {
                    await _reviveDecisionSource.Task;
                    _reviveDecisionSource = null;
                }
                
                // Turn cancel → revive
                if (_isReviving)
                {
                    await DoRevive(matchToken);
                    continue;
                }

                break;
            }
        }

        if (_pendingResult != MatchResult.None)
            await HandleGameOver(_pendingResult, CancellationToken.None);
    }

    private async UniTask ShowRevive(CancellationToken matchToken)
    {
        await UniTask.Delay(1000, cancellationToken: matchToken);
        GameplayUIManager.Instance.ReviveUI.Show();
    }
    
    // button call
    public void OnReviveDecision(bool acceptRevive)
    {
        if (acceptRevive)
        {
            _isReviving = true;
            _reviveCount++;
        }
        else
        {
            _pendingResult = MatchResult.PlayerLose;
            _turnCts?.Cancel();
            _cts?.Cancel();
        }
        
        GameLogger.Log("Revive");
        
        _reviveDecisionSource?.TrySetResult();
    }

    private async UniTask SnapshotTask(CancellationToken turnToken)
    {
        try
        {
            await UniTask.Delay(2500, cancellationToken: turnToken);
            arenaShrinkSystem.TakeSnapshot();
            TakePenguinSnapshot();
            _turnTakeSnapshot = _turn;
        
            GameLogger.Log("Snapshot: " +  _turnTakeSnapshot);
        
            OnTakeSnapshot?.Invoke();
        } catch(OperationCanceledException){}
    }
    
    private async UniTask DoRevive(CancellationToken matchToken)
    {
        GameLogger.Log("DORevive~!");
        
        // delay 1 frame => top unitask
        await UniTask.Yield(matchToken);
        GameplayManager.Instance.SetDampingPenguinCamera(Vector3.zero);
        
        // Revive Booster
        boosterExecutor.OnRevive();
        
        // Restore map
        arenaShrinkSystem.RestoreSnapshot();

        // Restore penguin
        await RestorePenguinSnapshot(matchToken);
        
        await UniTask.NextFrame(cancellationToken: matchToken);
        
        // Reset state
        GameplayManager.Instance.ResetCameraPenguinCamera();
        _isReviving    = false;
        _pendingResult = MatchResult.None;
        _turn = Mathf.Max(0, _turnTakeSnapshot - 1);
        
        OnRevive?.Invoke();
    }
    
    #region Penguin Snapshot
    private void TakePenguinSnapshot()
    {
        var prb = _penguinPlayer.Rigidbody;
        _playerSnapshot = new PenguinSnapshot
        {
            Position = prb.position,
            Rotation = Quaternion.Euler(0f, prb.rotation.eulerAngles.y, 0f),
            IsAlive = true
        };

        for (int i = 0; i < _npcs.Count; i++)
        {
            var rb = _npcs[i].Rigidbody;
            _npcSnapshots[i] = new PenguinSnapshot
            {
                Position = rb.position,
                Rotation = Quaternion.Euler(0f, rb.rotation.eulerAngles.y, 0f),
                IsAlive = _npcs[i].IsAlive
            };
        }
    }
    
    private async UniTask RestorePenguinSnapshot(CancellationToken matchToken)
    {
        RestorePenguin(_penguinPlayer.Rigidbody, _playerSnapshot);
        _penguinPlayer.ReviveReset();
        
        for (int i = 0; i < _npcs.Count; i++)
        {
            if(!_npcSnapshots[i].IsAlive)  continue;
            RestorePenguin(_npcs[i].Rigidbody, _npcSnapshots[i]);
            _npcs[i].ReviveReset();
        }
        
        await UniTask.Yield(matchToken);
        if (!_penguinPlayer.gameObject.activeSelf) _penguinPlayer.gameObject.SetActive(true);

        for (int i = 0; i < _npcs.Count; i++)
        {
            if(!_npcSnapshots[i].IsAlive)  continue;
            if(!_npcs[i].gameObject.activeSelf) _npcs[i].gameObject.SetActive(true);
        }
    }

    private static void RestorePenguin(Rigidbody rb, PenguinSnapshot snap)
    {
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        
        rb.velocity        = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        rb.MovePosition(snap.Position);
        rb.MoveRotation(snap.Rotation);
    }
    
    
    #endregion

    #region  Event Callbacks for Arena Shrink System

    private void OnShrinkStart()
    {

    }

    private void OnShrinkEnd()
    {
        if (!DataManager.Instance.PlayerData.IsTutorial)
        {
            GameplayUIManager.Instance.TutorialUI.ShowBlinkEffect(false);
            GameplayUIManager.Instance.TutorialUI.ShowTextObject(false);
        }
    }

    #endregion
    
    private async UniTask HandleGameOver(MatchResult result, CancellationToken token)
    {
        //await penguinPhase.DisablePenguins();
        GameLogger.Log(result.ToString());
        //await characterPhase.ReturnToCharacter(token);

        await UniTask.Delay(1000, cancellationToken: token);

        if (result == MatchResult.PlayerWin)
        {
            if(AdsCountDownManager.Instance != null && ManagerAds.ins != null && !ManagerAds.ins.isShowInterEndTurn) 
                AdsCountDownManager.Instance.ShowInterAds("WIN");
            
            GameplayUIManager.Instance.WinUI.Show();
        }
        else if (result == MatchResult.PlayerLose)
        {
            if(AdsCountDownManager.Instance != null && ManagerAds.ins != null && !ManagerAds.ins.isShowInterEndTurn) 
                AdsCountDownManager.Instance.ShowInterAds("LOSE");
            
            GameplayUIManager.Instance.LoseUI.Show();
        }
    }

    private void OnDestroy()
    {
        resultChecker.OnResultChanged -= OnResultChanged;
        arenaShrinkSystem.OnShrinkStart -= OnShrinkStart;
        arenaShrinkSystem.OnShrinkEnd -= OnShrinkEnd;
        _cts?.Cancel();
        _cts?.Dispose();
        _turnCts?.Cancel();
        _turnCts?.Dispose();
    }
}