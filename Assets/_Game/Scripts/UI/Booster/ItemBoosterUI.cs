using Cysharp.Text;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemBoosterUI : MonoBehaviour
{
    [Header("Common")]
    [SerializeField] private Image     iconImage;
    [SerializeField] private TextMeshProUGUI cardNameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private TextMeshProUGUI priceText;
    
    [Header("Unlocked")]
    [SerializeField] private GameObject unlockedGroup;

    [Header("Locked")]
    [SerializeField] private GameObject     lockedGroup;
    [SerializeField] private TextMeshProUGUI unlockLevelText;

    // =============================================
    // Setup
    // =============================================

    public void Setup(BoosterCardSO card, bool isUnlocked)
    {
        if (card == null) return;

        // Icon
        if (iconImage != null && card.icon != null)
            iconImage.sprite = card.icon;
        
        // Texts
        if (cardNameText   != null) cardNameText.text   = card.cardName;
        if (descriptionText != null) descriptionText.text = card.description;
        if (priceText      != null) priceText.text      = card.price.ToString();

        // Locked / Unlocked
        bool locked = !isUnlocked;
        if (unlockedGroup != null) unlockedGroup.SetActive(!locked);
        if (lockedGroup   != null) lockedGroup.SetActive(locked);

        if (locked && unlockLevelText != null)
            unlockLevelText.text = ZString.Concat("Unlock\nWin ", card.unlockAfterWins, " times");
    }
    
}