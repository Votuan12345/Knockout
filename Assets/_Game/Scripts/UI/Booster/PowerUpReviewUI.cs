using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using Coffee.UIEffects;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpReviewUI : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private GameObject panelRoot;
    
    [SerializeField] private Image cardIcon;
    [SerializeField] private TextMeshProUGUI cardNameTxt;
    
    [SerializeField] private float slideInDuration = 0.4f;
    [SerializeField] private float slideOutDuration = 0.4f;
    
    [SerializeField] private List<UIEffect> fadeEffects = new List<UIEffect>();
    
    private Sequence fadeSequence;
    
    // =============================================
    // Public API
    // =============================================
    
    public async UniTask ShowAsync(BoosterCardSO card, CancellationToken token)
    {
        if (card == null) return;

        cardIcon.sprite = card.icon;
        cardNameTxt.SetText(card.cardName);
        
        panelRoot.SetActive(true);

        await ShowFadeEffect(1f, 0f, token);
    }
    
    public async UniTask HideAsync(CancellationToken token)
    {
        if (!panelRoot.activeSelf) return;

        await ShowFadeEffect(0f, 1f, token);
        
        panelRoot.SetActive(false);
    }

    public void Hide()
    {
        panelRoot.SetActive(false);
        SetFadeEffect(1f);
    }
    
    public async UniTask ShowFadeEffect(float fadeStart, float fadeEnd, CancellationToken token)
    {
        fadeSequence?.Kill();
        
        fadeSequence = DOTween.Sequence()
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);

        foreach (var effect in fadeEffects)
        {
            if (effect != null && effect.gameObject.activeSelf)
            {
                var e = effect;

                e.transitionRate = fadeStart;

                fadeSequence.Join(
                    DOTween.To(() => e.transitionRate, x => e.transitionRate = x, fadeEnd, 0.4f)
                        .SetEase(Ease.OutSine)
                );
            }
        }

        if (fadeSequence.Duration() <= 0f)
            return;

        try
        {
            await fadeSequence.Play().ToUniTask(cancellationToken: token);
        }
        catch (System.OperationCanceledException)
        {
        }
    }

    private void SetFadeEffect(float alpha)
    {
        fadeSequence?.Kill();
        
        foreach (var effect in fadeEffects)
        {
            if (effect != null)
            {
                var e = effect;
                e.transitionRate = alpha;
            }
        }
    }
    
    private void OnDisable()
    {
        fadeSequence?.Kill();
    }
    
    #if UNITY_EDITOR
    [Button("Find UI Effect")]
    private void FindUIEffect()
    {
        fadeEffects.Clear();
        fadeEffects.AddRange(GetComponentsInChildren<UIEffect>());
    }
    #endif
}