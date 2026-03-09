using System.Collections;
using System.Collections.Generic;
using Game.Camera;
using UnityEngine;
using System;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private CameraSwitcher cameraSwitcher;
    [SerializeField] private CameraController cameraController;
    
    public event Action<int> OnTierChange;
    
    public CameraController CameraController => cameraController;
    public CameraSwitcher CameraSwitcher => cameraSwitcher;
    
    public void ChangeTier(int tier)
    {
        OnTierChange?.Invoke(tier);
    }
}
