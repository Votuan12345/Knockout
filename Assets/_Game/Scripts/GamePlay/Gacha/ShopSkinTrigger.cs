using System;
using UnityEngine;

public class ShopSkinTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConst.PlayerTag))
        {
            GameplayUIManager.Instance.GachaShopUI.Show();
        }
    }
}