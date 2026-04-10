using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomeUI : MonoBehaviour
{
    [SerializeField] private HomeNavigator navigator;

    private void Start()
    {
        if (ManagerAds.ins != null)
        {
            ManagerAds.ins.ResetBannerPos();
            ManagerAds.ins.ShowBannerGame();
        }
        
        navigator.Init();
    }
}
