using Cysharp.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Sirenix.OdinInspector;

public class PenguinUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI powerText;
    [SerializeField] private Button tapRemove;
    [SerializeField] private Button tapAdd;
    [SerializeField] private Button unlockPowerButton;

    [SerializeField] private List<Image> powerImages = new List<Image>();
    [SerializeField] private Sprite noPowerSprite;

    [Header("Config")] 
    [SerializeField] private PenguinForceConfig config;

    // Runtime
    private readonly List<Sprite> _powerSprites = new List<Sprite>();
    private int _currentPower;
    private int _currentMaxPower;
    private bool _hardUnlocked;

    // Tutorial helpers
    public bool WasAddTapped { get; private set; }
    public bool WasRemoveTapped { get; private set; }
    public void ResetAddTapped() => WasAddTapped = false;
    public void ResetRemoveTapped() => WasRemoveTapped = false;

    // =============================================
    // Init
    // =============================================

    public void Init()
    {
        _powerSprites.Clear();
        foreach (var image in powerImages)
            _powerSprites.Add(image.sprite);

        _currentMaxPower = config.softMaxTier;
        _hardUnlocked = false;

        SetHardItemsActive(false);
    }

    private void OnEnable()
    {
        if (_powerSprites.Count == 0) Init();

        _currentPower = 3;
        GameplayManager.Instance.ChangeTier(_currentPower);
        UpdateUI();
    }

    private void Start()
    {
        tapAdd.onClick.AddListener(OnClickTapToAdd);
        tapRemove.onClick.AddListener(OnClickTapToRemove);
        unlockPowerButton.onClick.AddListener(OnClickUnlockPower);
    }

    // =============================================
    // Button Handlers
    // =============================================

    private void OnClickTapToRemove()
    {
        if (_currentPower <= config.minTier) return;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        _currentPower = Mathf.Clamp(_currentPower - 1, config.minTier, _currentMaxPower);
        GameplayManager.Instance.ChangeTier(_currentPower);
        UpdateUI();
        WasRemoveTapped = true;
    }

    private void OnClickTapToAdd()
    {
        if (_currentPower >= _currentMaxPower) return;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        _currentPower = Mathf.Clamp(_currentPower + 1, config.minTier, _currentMaxPower);
        GameplayManager.Instance.ChangeTier(_currentPower);
        UpdateUI();
        WasAddTapped = true;
    }

    private void OnClickUnlockPower()
    {
        if (ManagerAds.ins == null)
        {
            UnlockHardTier();
            return;
        }

        ManagerAds.ins.ShowRewarded(_ => UnlockHardTier(), "REWARD_UNLOCK_POWER");
    }

    // =============================================
    // Unlock Hard Tier
    // =============================================

    private void UnlockHardTier()
    {
        if (_hardUnlocked) return;

        _hardUnlocked = true;
        _currentMaxPower = config.hardMaxTier;

        // Enable 5 item hard
        SetHardItemsActive(true);

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        UpdateUI();
    }

    // =============================================
    // UI Update
    // =============================================

    private void UpdateUI()
    {
        powerText.SetText(ZString.Concat("Power ", _currentPower));

        // Update power images
        for (int i = 0; i < powerImages.Count; i++)
        {
            if (powerImages[i] == null) continue;

            if (!powerImages[i].gameObject.activeSelf) continue;

            powerImages[i].sprite = i < _currentPower
                ? _powerSprites[i]
                : noPowerSprite;
        }

        UpdateButtons();
    }

    private void UpdateButtons()
    {
        //bool atSoftMax = _currentPower >= config.softMaxTier;
        var playerData = DataManager.Instance.PlayerData;
        bool isTutorial = playerData.IsTutorialBasicDone && playerData.IsTutorialPowerUpDone;
        
        if ((!isTutorial || _hardUnlocked) && unlockPowerButton.gameObject.activeSelf)
        {
            //tapAdd.gameObject.SetActive(true);
            unlockPowerButton.gameObject.SetActive(false);
        }
        else if (isTutorial && !_hardUnlocked && !unlockPowerButton.gameObject.activeSelf)
        {
            unlockPowerButton.gameObject.SetActive(true);
        }
        // else
        // {
        //     tapAdd.gameObject.SetActive(!atSoftMax);
        //     unlockPowerButton.gameObject.SetActive(atSoftMax);
        // }
    }

    // =============================================
    // Helpers
    // =============================================

    private void SetHardItemsActive(bool active)
    {
        for (int i = config.softMaxTier; i < config.hardMaxTier && i < powerImages.Count; i++)
        {
            powerImages[i].gameObject.SetActive(active);
        }
    }

    public void SetRemoveInteractable(bool value) => tapRemove.interactable = value;
    public void SetAddInteractable(bool value) => tapAdd.interactable = value;

#if UNITY_EDITOR
    [SerializeField] private Transform parentItem;

    [Button("Find Item")]
    private void FindItem()
    {
        powerImages.Clear();
        powerImages.AddRange(parentItem.GetComponentsInChildren<Image>());
        powerImages.RemoveAt(0);
    }
#endif
}