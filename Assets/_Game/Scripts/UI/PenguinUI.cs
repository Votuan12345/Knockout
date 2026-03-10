using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PenguinUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private Button tapRemove;
    [SerializeField] private Button tapAdd;
    
    [SerializeField] private List<Image> powerImages = new List<Image>();
    [SerializeField] private Sprite powerSprite;
    [SerializeField] private Sprite noPowerSprite;
    
    private int currentPower = 3;

    private void OnEnable()
    {
        currentPower = 3;
        GameplayManager.Instance.ChangeTier(currentPower);
        UpdateUI();
    }

    private void Start()
    {
        tapAdd.onClick.AddListener(OnClickTapToAdd);
        tapRemove.onClick.AddListener(OnClickTapToRemove);
    }

    private void OnClickTapToRemove()
    {
        if (currentPower <= 1) return;
        
        currentPower = Mathf.Clamp(currentPower - 1, 1, 9);
        GameplayManager.Instance.ChangeTier(currentPower);
        UpdateUI();
    }

    private void OnClickTapToAdd()
    {
        if (currentPower >= 9) return;
        
        currentPower = Mathf.Clamp(currentPower + 1, 1, 9);
        GameplayManager.Instance.ChangeTier(currentPower);
        UpdateUI();
    }

    private void UpdateUI()
    {
        powerText.SetText(currentPower.ToString());

        for (int i = 0; i < powerImages.Count; i++)
        {
            if(powerImages[i] == null) continue;
            
            if (i < currentPower)
            {
                powerImages[i].sprite = powerSprite;
            }
            else 
            {
                powerImages[i].sprite = noPowerSprite;
            }
        }
    }
}
