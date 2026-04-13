using UnityEngine;
using UnityEngine.UI;
using System;

public enum SkinState { Lock, Equip, Equipped }

public class ItemSkinUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image bgImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private GameObject equippedObject;
    [SerializeField] private Button equipButton;
    [SerializeField] private Button unlockButton;
    [SerializeField] private GameObject lockOb;
    [SerializeField] private GameObject outlineEquiped;
    
    private SkinDataSO _dataSO;
    private SkinRuntimeData _dataRuntime;

    public SkinState CurrentState { get; private set; }
    public string Id => _dataSO?.Id;

    public event Action<ItemSkinUI> OnEquipClicked;
    public event Action<ItemSkinUI> OnUnlockClicked;

    private void Awake()
    {
        equipButton.onClick.AddListener(() => OnEquipClicked?.Invoke(this));
        unlockButton.onClick.AddListener(() => OnUnlockClicked?.Invoke(this));
    }

    public void Setup(SkinDataSO skinDataSO, SkinRuntimeData runtimeData, bool equipped)
    {
        _dataSO     = skinDataSO;
        _dataRuntime = runtimeData;

        if (equipped)
            CurrentState = SkinState.Equipped;
        else
            CurrentState = runtimeData.IsUnlocked(skinDataSO) ? SkinState.Equip : SkinState.Lock;

        if (iconImage != null) iconImage.sprite = skinDataSO.Icon;
        if (bgImage   != null) bgImage.sprite   = skinDataSO.Background;

        UpdateUI();
    }

    public void SetState(SkinState state)
    {
        CurrentState = state;
        UpdateUI();
    }

    public void UpdateUI()
    {
        equippedObject.SetActive(CurrentState == SkinState.Equipped);
        equipButton.gameObject.SetActive(CurrentState == SkinState.Equip);
        unlockButton.gameObject.SetActive(CurrentState == SkinState.Lock);
        outlineEquiped.SetActive(CurrentState == SkinState.Equipped);
        
        if (_dataSO.CanAdsUnlock)
        {
            unlockButton.gameObject.SetActive(CurrentState == SkinState.Lock);
            lockOb.SetActive(false);
        }
        else
        {
            unlockButton.gameObject.SetActive(false);
            lockOb.SetActive(CurrentState == SkinState.Lock);
        }
    }
}