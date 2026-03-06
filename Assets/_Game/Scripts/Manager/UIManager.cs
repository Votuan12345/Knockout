using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private InGameUI inGameUI;

    public InGameUI InGameUI => inGameUI;
    
    private void Start()
    {
   
    }

    public void PlaySFXButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
    }

}
