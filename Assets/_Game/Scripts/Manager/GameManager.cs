using System.Collections;
using System.Collections.Generic;
using Game.Camera;
using UnityEngine;
using System;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private bool enableLog = true;
    
    public MapId CurrentMapId { get; private set; } = MapId.IceArena;

    protected override void Awake()
    {
        base.Awake();
        DontDestroyOnLoad(gameObject);
        
        GameLogger.EnableLogging = enableLog;
    }
}
