using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NewCardUnlockUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject      panelRoot;
    [SerializeField] private Image           cardIcon;
    [SerializeField] private TextMeshProUGUI cardNameTxt;
    [SerializeField] private TextMeshProUGUI descriptionTxt;
    [SerializeField] private TextMeshProUGUI progressTxt;  // "2/3"
    [SerializeField] private Image           progressBar;  // fillAmount
    [SerializeField] private GameObject      newUnlockBadge; 

    [Header("Animation")]
    [SerializeField] private RectTransform cardRect;
    [SerializeField] private CanvasGroup   canvasGroup;
    [SerializeField] private float         showDuration = 0.4f;
    [SerializeField] private float         hideDuration = 0.3f;

    private UniTaskCompletionSource _continueTcs;

    private void Awake()
    {
        panelRoot.SetActive(false);
    }

    // =============================================
    // Public API
    // =============================================
    
    public async UniTask ShowNextCardProgress(
        BoosterCardSO nextCard,
        int totalWins,
        int winsPerUnlock,
        CancellationToken token)
    {
        if (nextCard == null) return;
        
        int startWins    = nextCard.unlockAfterWins - winsPerUnlock;
        int winsInCycle  = totalWins - startWins;          
        float progress   = (float)winsInCycle / winsPerUnlock; 
        
        cardIcon.sprite = nextCard.icon;
        cardNameTxt.SetText(nextCard.cardName);
        descriptionTxt.SetText(nextCard.description);
        progressTxt.gameObject.SetActive((true));
        progressTxt.SetText($"{winsInCycle}/{winsPerUnlock}");

        if (progressBar != null) progressBar.fillAmount = 0f;
        if (newUnlockBadge != null) newUnlockBadge.SetActive(false);
        
        if (progressBar != null)
        {
            await progressBar
                .DOFillAmount(progress, 0.6f)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true)
                .ToUniTask(cancellationToken: token);
        }
    }
}