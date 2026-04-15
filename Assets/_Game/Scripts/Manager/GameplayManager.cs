using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading;
using Cinemachine;
using Cysharp.Threading.Tasks;
using Game.Camera;

public class GameplayManager : Singleton<GameplayManager>
{
    [Header("Gameplay Settings")]
    [SerializeField] private CameraSwitcher cameraSwitcher;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MatchGameController matchGameController;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private CinemachineVirtualCamera cameraPenguin;
    [SerializeField] private PlayerBoosterInventory playerBoosterInventory;
    [SerializeField] private List<NpcBoosterInventory> npcBoosterInventories;
    
    [Header("VFX Dead")]
    [SerializeField] private List<SplashEffectInfo> splashEffects;
    [SerializeField] private Transform splashEffectParent;
    
    [Header("VFX Hit")]
    [SerializeField] private List<GameObject> hitEffects;
    [SerializeField] private Transform hitEffectParent;
    
    public event Action<int> OnTierChange;
    
    public CameraController CameraController => cameraController;
    public CameraSwitcher CameraSwitcher => cameraSwitcher;
    public PlayerBoosterInventory PlayerBoosterInventory => playerBoosterInventory;
    
    private Vector3 _oldDampingCameraPenguin;
    private Cinemachine3rdPersonFollow _penguinFollow;
    
    private ObjectPool<GameObject> _deadVFXPool;
    private readonly Dictionary<int, ObjectPool<GameObject>> _hitVFXPools = new();
    
    private CancellationTokenSource _cts;
    
    private void Start()
    {
        _cts = new CancellationTokenSource();
        
        mapManager.SpawnMap(GameManager.Instance.CurrentMapId);
        matchGameController.Initialize(mapManager.CurrentMap, mapManager.PenguinNpcs, mapManager.PenguinPlayer);
        
        matchGameController.StartGame(); 
        _penguinFollow = cameraPenguin.GetCinemachineComponent<Cinemachine3rdPersonFollow>();

        _oldDampingCameraPenguin = _penguinFollow.Damping;
        
        var splashEffect = splashEffects.Find(x => x.MapId == GameManager.Instance.CurrentMapId).SplashEffect;

        if (splashEffect != null)
        {
            _deadVFXPool = new ObjectPool<GameObject>(splashEffect, splashEffectParent, 2);
        }

        if (hitEffects != null && hitEffects.Count > 0)
        {
            for (int i = 0; i < hitEffects.Count; i++)
            {
                _hitVFXPools.Add(i, new ObjectPool<GameObject>(hitEffects[i], hitEffectParent, 1));
            }
        }
    }
    
    public void ChangeTier(int tier)
    {
        OnTierChange?.Invoke(tier);
    }

    public void OnReviveDecision(bool acceptRevive)
    {
        matchGameController.OnReviveDecision(acceptRevive);
    }
    
    public void SetUpRestartGame()
    {
        matchGameController.SetupBeforeStartGame();
        playerBoosterInventory.ResetInventory();

        foreach (var npc in npcBoosterInventories)
        {
            npc.ResetInventory();
        }
    }

    public void RestartGame()
    {
        matchGameController.StartMatch();
    }

    public void ReturnToHome()
    {
        SceneLoader.Instance.LoadScene(SceneId.Home).Forget();
    }

    public void SetDampingPenguinCamera(Vector3 newDampingCamera)
    {
        _penguinFollow.Damping = newDampingCamera;
    }

    public void ResetCameraPenguinCamera()
    {
        _penguinFollow.Damping = _oldDampingCameraPenguin;
    }

    public async UniTask ShowSplashEffect(Vector3 position)
    {
        if (_deadVFXPool != null)
        {
            var splashEffect = _deadVFXPool.Get();

            if (matchGameController != null)
            {
                splashEffect.transform.position = new Vector3(position.x, matchGameController.Arena.groundY, position.z);
            }
            else
            {
                splashEffect.transform.position = position;
            }

            try
            {
                await UniTask.WaitUntil(() => !splashEffect.gameObject.activeSelf, cancellationToken: _cts.Token);
            }
            catch(OperationCanceledException){}
            
            HideSplashEffect(splashEffect);
        }
    }

    private void HideSplashEffect(GameObject splashEffect)
    {
        _deadVFXPool.Release(splashEffect);
    }

    public async UniTask ShowHitEffect(Vector3 position, float delay = 0f)
    {
        int index = UnityEngine.Random.Range(0, hitEffects.Count);

        if (_hitVFXPools.TryGetValue(index, out ObjectPool<GameObject> pool))
        {
            await UniTask.Delay(TimeSpan.FromSeconds(delay), cancellationToken: _cts.Token);
            
            var hitEffect = pool.Get();
            hitEffect.transform.position = position;

            await UniTask.WaitUntil(() => !hitEffect.gameObject.activeSelf, cancellationToken: _cts.Token);
            
            pool.Release(hitEffect);
        }
    }

    private void OnDestroy()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}


