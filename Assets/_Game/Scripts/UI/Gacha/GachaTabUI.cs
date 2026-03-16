using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaTabUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI labelText;
    [SerializeField] private GameObject activeIndicator; 

    private GachaTabType _type;

    public event Action<GachaTabType> OnTabClicked;

    public GachaTabType Type => _type;
    
    public void Init(GachaTabType type, string label)
    {
        _type          = type;
        labelText.text = label;
        button.onClick.AddListener(() => OnTabClicked?.Invoke(_type));
    }

    public void SetActive(bool isActive)
    {
        if (activeIndicator != null)
            activeIndicator.SetActive(isActive);
    }
}