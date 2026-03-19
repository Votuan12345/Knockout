using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Cinemachine;
using Game.Camera;

public class GameplayManager : Singleton<GameplayManager>
{
    [SerializeField] private CameraSwitcher cameraSwitcher;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MatchGameController matchGameController;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private CinemachineVirtualCamera cameraPenguin;
    
    public event Action<int> OnTierChange;
    
    public CameraController CameraController => cameraController;
    public CameraSwitcher CameraSwitcher => cameraSwitcher;
    
    private Vector3 _oldDampingCameraPenguin;
    private Cinemachine3rdPersonFollow _penguinFollow;
    
    private void Start()
    {
        mapManager.SpawnMap(GameManager.Instance.CurrentMapId);
        matchGameController.Initialize(mapManager.CurrentMap, mapManager.PenguinNpcs, mapManager.PenguinPlayer);
        
        matchGameController.StartGame(); 
        _penguinFollow = cameraPenguin.GetCinemachineComponent<Cinemachine3rdPersonFollow>();

        _oldDampingCameraPenguin = _penguinFollow.Damping;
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
        SceneLoader.Instance.LoadScene(SceneId.Home);
    }

    public void SetDampingPenguinCamera(Vector3 newDampingCamera)
    {
        _penguinFollow.Damping = newDampingCamera;
    }

    public void ResetCameraPenguinCamera()
    {
        _penguinFollow.Damping = _oldDampingCameraPenguin;
    }
}
