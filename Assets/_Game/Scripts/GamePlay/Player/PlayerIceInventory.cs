using System;
using System.Collections.Generic;
using Cysharp.Text;
using UnityEngine;

public class PlayerIceInventory : MonoBehaviour, IIceCollector
{
    public void OnCollectIce(int value)
    {
        GameplayUIManager.Instance.ShowCollectedCoin(value);
    }
}