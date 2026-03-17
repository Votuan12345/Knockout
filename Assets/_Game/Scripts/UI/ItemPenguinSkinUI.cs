using System;
using UnityEngine;
using UnityEngine.UI;

public class ItemPenguinSkinUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image bgImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private GameObject equippedObject;
    [SerializeField] private Button equipButton;

    private SkinDataSO _dataSO;
    private SkinRuntimeData _dataRuntime;

    public SkinState CurrentState { get; private set; }
    public string Id => _dataSO?.Id;

    public event Action<ItemPenguinSkinUI> OnEquipClicked;
    
    private void Awake()
    {
        equipButton.onClick.AddListener(() => OnEquipClicked?.Invoke(this));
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
        
        if (CurrentState == SkinState.Lock)
        {
            gameObject.SetActive(false);
        }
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
    }
}