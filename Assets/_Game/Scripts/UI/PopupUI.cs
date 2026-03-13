using DG.Tweening;
using System;
using UnityEngine;

public class PopupUI : MonoBehaviour
{
    [SerializeField] protected GameObject panel;
    [SerializeField] protected RectTransform main;
    [SerializeField] protected float showDuration = 0.35f;
    [SerializeField] protected float hideDuration = 0.25f;
    [SerializeField] protected bool animateOnHide = true;

    protected bool canClick;

    protected virtual void AnimateShow(Action callback = null)
    {
        main.localScale = Vector3.zero;
        main.DOScale(Vector3.one, showDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                OnShowComplete();
                callback?.Invoke();
            });
    }

    protected virtual void AnimateHide(Action callback = null)
    {
        canClick = false;

        main.localScale = Vector3.one;
        main.DOScale(Vector3.zero, hideDuration)
            .SetEase(Ease.Linear)
            .SetUpdate(true)
            .OnComplete(() =>
            {
                OnHideComplete();
                callback?.Invoke();
            });
    }

    protected virtual void OnShowComplete()
    {
        canClick = true;
    }

    protected virtual void OnHideComplete()
    {
        panel.SetActive(false);
    }

    public virtual void Show(Action callback = null)
    {
        panel?.SetActive(true);
        AnimateShow(callback);
    }

    public virtual void Hide(Action callback = null)
    {
        if (animateOnHide)
        {
            AnimateHide(callback);
        }
        else
        {
            canClick = false;
            OnHideComplete();
            callback?.Invoke();
        }
    }

    protected virtual void OnDestroy()
    {
        main.DOKill();
    }
}