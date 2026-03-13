using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeUI : MonoBehaviour
{
    [SerializeField] private SkinPanel skinPanel;
    
    public SkinPanel SkinPanel => skinPanel;
    
    private void Awake()
    {
        skinPanel.Init();
    }
}
