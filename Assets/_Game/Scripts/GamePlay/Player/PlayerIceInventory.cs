using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIceInventory : MonoBehaviour, IIceCollector
{
    public void OnCollectIce(int value)
    {
        GameManager.Instance.ClaimCoin(value);
    }
}