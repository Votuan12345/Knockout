using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PenguinUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField, Range(1, 10)] private int minPower = 1;
    [SerializeField, Range(1, 10)] private int maxPower = 10;
    [SerializeField] private Button tapRemove;
    [SerializeField] private Button tapAdd;
    
    [SerializeField] private List<Image> powerImages = new List<Image>();
    [SerializeField] private Sprite noPowerSprite;
    
    private readonly List<Sprite> powerSprites = new List<Sprite>();
    
    private int currentPower = 3;

    // ── Tutorial helpers ────────────────────────────────────────────────────
    public bool WasAddTapped    { get; private set; }
    public bool WasRemoveTapped { get; private set; }

    public void ResetAddTapped()    => WasAddTapped    = false;
    public void ResetRemoveTapped() => WasRemoveTapped = false;
    
    public void Init()
    {
        powerSprites.Clear();
        foreach (var image in powerImages)
        {
            powerSprites.Add(image.sprite);
        }
    }

    private void OnEnable()
    {
        if(powerSprites.Count == 0) Init();
        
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
        if (currentPower <= minPower) return;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        
        currentPower = Mathf.Clamp(currentPower - 1, minPower, maxPower);
        GameplayManager.Instance.ChangeTier(currentPower);
        UpdateUI();
        WasRemoveTapped = true;
    }

    private void OnClickTapToAdd()
    {
        if (currentPower >= maxPower) return;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        
        currentPower = Mathf.Clamp(currentPower + 1, minPower, maxPower);
        GameplayManager.Instance.ChangeTier(currentPower);
        UpdateUI();
        WasAddTapped = true;
    }

    private void UpdateUI()
    {
        powerText.SetText(ZString.Concat("Power ", currentPower));

        for (int i = 0; i < powerImages.Count; i++)
        {
            if(powerImages[i] == null) continue;
            
            if (i < currentPower)
            {
                powerImages[i].sprite = powerSprites[i];
            }
            else 
            {
                powerImages[i].sprite = noPowerSprite;
            }
        }
    }

    public void SetRemoveInteractable(bool value)
    {
        tapRemove.interactable = value;
    }  
    
    public void SetAddInteractable(bool value)
    {
        tapAdd.interactable = value;
    }
}
