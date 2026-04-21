using System;
using System.Collections.Generic;
using Cysharp.Text;
using UnityEngine;

public class PlayerIceInventory : MonoBehaviour, IIceCollector
{
    public void OnCollectIce(int value)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxCollect);
        GameplayUIManager.Instance.ShowCollectedCoin(value);
    }
}