using Cysharp.Threading.Tasks;
using System.Threading;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaResultUI : PopupUI
{
    [Header("Egg Animation")]
    [SerializeField] private GameObject eggObject;
    [SerializeField] private GameObject resultObject;

    [Header("Result")]
    [SerializeField] private Image skinIconImage;
    [SerializeField] private Image skinBgImage;
    [SerializeField] private TextMeshProUGUI skinNameText;
    [SerializeField] private TextMeshProUGUI duplicateText; 
    [SerializeField] private Button equipButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private GameObject confettiEffect;

    [Header("Timing")]
    [SerializeField] private float eggShakeDuration = 0.8f;
    [SerializeField] private float revealDelay      = 0.5f;

    private GachaResult _result;
    private CancellationTokenSource _cts;

    private void Awake()
    {
        equipButton.onClick.AddListener(OnClickEquip);
        closeButton.onClick.AddListener(() => Hide());
    }

    public void ShowResult(GachaResult result)
    {
        _result = result;

        Show();

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        PlayRevealAnimation(_cts.Token).Forget();
    }

    private async UniTaskVoid PlayRevealAnimation(CancellationToken token)
    {
        // Reset state
        eggObject.SetActive(true);
        resultObject.SetActive(false);
        equipButton.gameObject.SetActive(false);

        // Egg shake
        await eggObject.transform
            .DOShakeRotation(eggShakeDuration, new Vector3(0, 0, 15f), 10, 90f)
            .ToUniTask(cancellationToken: token);

        // Egg scale up → biến mất
        await eggObject.transform
            .DOScale(1.3f, 0.2f)
            .ToUniTask(cancellationToken: token);

        eggObject.SetActive(false);

        // Delay nhỏ
        await UniTask.Delay(
            System.TimeSpan.FromSeconds(revealDelay),
            cancellationToken: token
        );

        // Show result
        SetupResult(_result);
        resultObject.SetActive(true);

        // Scale in animation
        resultObject.transform.localScale = Vector3.zero;
        await resultObject.transform
            .DOScale(1f, 0.3f)
            .SetEase(Ease.OutBack)
            .ToUniTask(cancellationToken: token);

        // Confetti
        if (confettiEffect != null)
            confettiEffect.gameObject.SetActive(true);

        equipButton.gameObject.SetActive(true);
    }

    private void SetupResult(GachaResult result)
    {
        skinIconImage.sprite = result.Item.Icon;
        skinBgImage.sprite   = result.Item.Background;
        skinNameText.text    = result.Item.SkinName;

        if (duplicateText != null)
            duplicateText.gameObject.SetActive(result.IsDuplicate);
    }

    private void OnClickEquip()
    {
        if (_result?.Item == null) return;
        GameManager.Instance.EquipSkin(_result.Item.Id, _result.Item.SkinType);
        Hide();
    }

    public override void Hide(System.Action callback = null)
    {
        base.Hide(callback);
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
    }
}