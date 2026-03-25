using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using Coffee.UIExtensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GachaOpenUI : MonoBehaviour
{
    [Header("Egg")] 
    [SerializeField] private Transform eggTransform;
    [SerializeField] private Transform eggModelRoot;
    [SerializeField] private MeshFilter eggMeshFilter;
    [SerializeField] private MeshRenderer eggRenderer;
    [SerializeField] private Button clickArea;
        
    [Header("Result")] 
    [SerializeField] private RectTransform penguinTransform;
    [SerializeField] private Image penguinImage;
    [SerializeField] private TextMeshProUGUI skinNameText;
    [SerializeField] private UIParticle confetti;
    [SerializeField] private GameObject clickTxtObject;
    
    [Header("Egg Spawn")] 
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;
    [SerializeField] private float fallDuration = 0.7f;
    [SerializeField] private float rotateDuration = 2f;
    [SerializeField] private Transform modeEgg;
    [SerializeField] private float scaleModel = 80f;
    
    [Header("Panel")] 
    [SerializeField] private RectTransform panelTransform;
    
    private GachaResult _result;
    private System.Action _onClose;

    private int _clickCount = 0;
    private bool _isRevealed = false;
    private Tween _rotateTween;
    private bool _canClick;

    private CancellationTokenSource _cts;

    // =============================================
    // Show
    // =============================================

    public void ShowGacha(GachaResult result, Sprite eggSprite, Mesh eggMesh, Vector3 localScale, Vector3 localPosition, Material[] materials,
        System.Action onClose)
    {
        _result = result;
        _onClose = onClose;

        // Reset state
        _clickCount = 0;
        _isRevealed = false;
        clickArea.interactable = true;
        _canClick = false;

        // Reset transforms
        eggTransform.transform.position = startPoint.position;
        eggTransform.localScale = Vector3.one;
        eggTransform.localRotation = Quaternion.identity;
        penguinTransform.localScale = Vector3.zero;
        penguinTransform.gameObject.SetActive(false);
        skinNameText.gameObject.SetActive(false);
        clickTxtObject.SetActive(false);
        eggTransform.gameObject.SetActive(true);

        // Setup penguin image
        penguinImage.sprite = result.Item.Icon;
        skinNameText.text = result.Item.SkinName;
        eggMeshFilter.mesh = eggMesh;
        eggRenderer.sharedMaterials = materials;
        modeEgg.localScale = localScale * scaleModel;
        modeEgg.transform.localPosition = localPosition;
        
        // Camera render
        //.Instance.ShowCameraRender(true);
        
        // Show panel
        panelTransform.localScale = Vector3.zero;
        gameObject.SetActive(true);

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        PlayEnter(_cts.Token).Forget();
    }

    // =============================================
    // Enter animation: panel scale up → trứng rơi → bắt đầu quay
    // =============================================

    private async UniTaskVoid PlayEnter(CancellationToken token)
    {
        // Panel scale up
        await panelTransform
            .DOScale(Vector3.one, 0.3f)
            .SetUpdate(true)
            .SetEase(Ease.OutBack)
            .ToUniTask(cancellationToken: token);
        
        // animation egg drop
        await eggTransform
            .DOMoveY(endPoint.transform.position.y, fallDuration)
            .SetUpdate(true)
            .SetEase(Ease.OutBack)
            .ToUniTask(cancellationToken: token);
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_eggAppear);
        
        // can click 
        _canClick = true;
        clickTxtObject.SetActive(true);
        
        // animation egg rotate
        StartRotate();
    }

    private void StartRotate()
    {
        _rotateTween?.Kill();
        _rotateTween = eggTransform
            .DORotate(new Vector3(0f, 360f, 0f), rotateDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetUpdate(true)
            .SetLoops(-1, LoopType.Restart);
    }

    // =============================================
    // Click area
    // =============================================

    private void Awake()
    {
        clickArea.onClick.AddListener(OnClickScreen);
    }

    private void OnClickScreen()
    {
        if (_isRevealed || !_canClick) return;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_eggHatch);
        _clickCount++;

        if (_clickCount < 3)
        {
            ShakeEgg().Forget();
        }
        else
        {
            // Click lần 3 → reveal
            _isRevealed = true;
            clickArea.interactable = false;
            
            Reveal(_cts.Token).Forget();
        }
    }

    // =============================================
    // Shake — don't kill rotateTween
    // =============================================

    private async UniTaskVoid ShakeEgg()
    {
        _canClick = false;
        await eggTransform
            .DOShakePosition(0.4f, new Vector3(18f, 8f, 0f), 12, 90f)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: _cts.Token);
        _canClick = true;
    }

    // =============================================
    // Reveal: thu nhỏ trứng → scale penguin lên → confetti → delay → đóng
    // =============================================

    private async UniTaskVoid Reveal(CancellationToken token)
    {
        _rotateTween?.Kill();

        await eggTransform
            .DOScale(Vector3.one * 0.01f, 0.25f)
            .SetUpdate(true)
            .SetEase(Ease.InBack)
            .ToUniTask(cancellationToken: token);

        eggTransform.gameObject.SetActive(false);
        clickTxtObject.SetActive(false);
        
        // Scale chim cánh cụt từ 0.1 → 1
        penguinTransform.gameObject.SetActive(true);
        penguinTransform.localScale = new Vector3(0.1f, 0.1f, 0.1f);

        await penguinTransform
            .DOScale(Vector3.one, 0.4f)
            .SetUpdate(true)
            .SetEase(Ease.OutBack)
            .ToUniTask(cancellationToken: token);
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_tada);
        skinNameText.gameObject.SetActive(true);

        // Confetti
        if (confetti != null)
        {
            confetti.Play();
        }

        // Delay 3s
        await UniTask.Delay(3000, ignoreTimeScale: true, cancellationToken: token);

        Close();
    }

    // =============================================
    // Close
    // =============================================

    private void Close()
    {
        _rotateTween?.Kill();

        panelTransform
            .DOScale(Vector3.zero, 0.25f)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                //GameplayManager.Instance.ShowCameraRender(false);
                gameObject.SetActive(false);
                _onClose?.Invoke();
            });
    }

    private void OnDisable()
    {
        _rotateTween?.Kill();
    }

    private void OnDestroy()
    {
        _rotateTween?.Kill();
        _cts?.Cancel();
        _cts?.Dispose();
    }
}