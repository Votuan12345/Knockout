using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Threading;
using Cinemachine;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Camera;

public class GameplayManager : Singleton<GameplayManager>
{
    [Header("Gameplay Settings")]
    [SerializeField] private CameraSwitcher cameraSwitcher;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MatchGameController matchGameController;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private CinemachineVirtualCamera cameraPenguin;
    [SerializeField] private BoosterExecutor boosterExecutor;
    
    [Header("VFX Dead")]
    [SerializeField] private List<SplashEffectInfo> splashEffects;
    [SerializeField] private Transform splashEffectParent;
    
    [Header("VFX Hit")]
    [SerializeField] private List<GameObject> hitEffects;
    [SerializeField] private Transform hitEffectParent;
    
    public event Action<int> OnTierChange;
    
    public CameraController CameraController => cameraController;
    public CameraSwitcher CameraSwitcher => cameraSwitcher;
    public Cinemachine3rdPersonFollow PenguinFollow => _penguinFollow;
    public BoosterExecutor BoosterExecutor => boosterExecutor;
    
    private Vector3 _oldDampingCameraPenguin;
    private Cinemachine3rdPersonFollow _penguinFollow;
    private float _originalCameraPenguinDistance;
    
    private ObjectPool<GameObject> _deadVFXPool;
    private readonly Dictionary<int, ObjectPool<GameObject>> _hitVFXPools = new();
    
    private CancellationTokenSource _cts;
    
    private void Start()
    {
        _cts = new CancellationTokenSource();
        
        mapManager.SpawnMap(GameManager.Instance.CurrentMapId);
        matchGameController.Initialize(mapManager.CurrentMap, mapManager.PenguinNpcs, mapManager.PenguinPlayer, boosterExecutor);
        
        _penguinFollow = cameraPenguin.GetCinemachineComponent<Cinemachine3rdPersonFollow>();
        _originalCameraPenguinDistance = _penguinFollow.CameraDistance;
        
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
        
        matchGameController.StartGame(); 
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
    
    public void TweenCameraDistance(float targetDistance, float duration)
    {
        DOTween.Kill("CameraDistance");
        
        DOTween.To(
                () => _penguinFollow.CameraDistance,
                x  => _penguinFollow.CameraDistance = x,
                targetDistance,
                duration)
            .SetEase(Ease.OutBack)
            .SetLink(_penguinFollow.gameObject)
            .SetId("CameraDistance"); 
    }

    public void ResetCameraDistance(float duration)
    {
        DOTween.Kill("CameraDistance");
        
        if (duration == 0)
        {
            _penguinFollow.CameraDistance = _originalCameraPenguinDistance;
        }
        else
        {
            DOTween.To(
                    () => _penguinFollow.CameraDistance,
                    x  => _penguinFollow.CameraDistance = x,
                    _originalCameraPenguinDistance,
                    duration)
                .SetEase(Ease.InSine)
                .SetLink(_penguinFollow.gameObject)
                .SetId("CameraDistance");
        }
    }

    private void OnDestroy()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}


