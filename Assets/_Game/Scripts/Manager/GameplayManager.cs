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
    [SerializeField] private CameraSwitcher cameraSwitcher;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MatchGameController matchGameController;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private CinemachineVirtualCamera cameraPenguin;
    [SerializeField] private List<SplashEffectInfo> splashEffects;
    [SerializeField] private Transform splashEffectParent;
    
    public event Action<int> OnTierChange;
    
    public CameraController CameraController => cameraController;
    public CameraSwitcher CameraSwitcher => cameraSwitcher;
    
    private Vector3 _oldDampingCameraPenguin;
    private Cinemachine3rdPersonFollow _penguinFollow;
    
    private ObjectPool<GameObject> _objectPool;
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
            _objectPool = new ObjectPool<GameObject>(splashEffect, splashEffectParent, 2);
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
        if (_objectPool != null)
        {
            var splashEffect = _objectPool.Get();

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

    public void HideSplashEffect(GameObject splashEffect)
    {
        _objectPool.Release(splashEffect);
    }

    private void OnDestroy()
    {
        _cts.Cancel();
        _cts.Dispose();
    }
}


