using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Game.Camera;

public class GameplayManager : Singleton<GameplayManager>
{
    [SerializeField] private CameraSwitcher cameraSwitcher;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private MatchGameController matchGameController;
    [SerializeField] private Camera cameraRender;
    [SerializeField] private MapManager mapManager;
    
    public event Action<int> OnTierChange;
    
    public CameraController CameraController => cameraController;
    public CameraSwitcher CameraSwitcher => cameraSwitcher;

    private void Start()
    {
        mapManager.SpawnMap(GameManager.Instance.CurrentMapId);
        matchGameController.Initialize(mapManager.CurrentMap, mapManager.PenguinNpcs, mapManager.PenguinPlayer);
        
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
        SceneLoader.Instance.LoadScene(SceneId.Home);
    }

    public void ShowCameraRender(bool show)
    {
        cameraRender.gameObject.SetActive(show);
    }
}
