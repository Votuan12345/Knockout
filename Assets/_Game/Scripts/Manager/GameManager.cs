using System.Collections;
using System.Collections.Generic;
using Game.Camera;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private CameraSwitcher cameraSwitcher;
    
    public CameraSwitcher CameraSwitcher => cameraSwitcher;
}
