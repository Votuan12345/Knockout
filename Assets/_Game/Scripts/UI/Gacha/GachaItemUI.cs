using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaItemUI : MonoBehaviour
{
    [SerializeField] private Image bgImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI percentText;
    [SerializeField] private GameObject ownedBadge;

    private GachaItemSO _data;

    public void Setup(GachaItemSO data, float percent, bool owned)
    {
        _data = data;

        if (bgImage != null) bgImage.sprite = data.Background;
        if (iconImage != null) iconImage.sprite = data.Icon;
        if (nameText != null) nameText.text = data.SkinName;
        if (percentText != null) percentText.text = $"{percent:F1}%";

        if (ownedBadge != null)
            ownedBadge.SetActive(owned);
    }
}