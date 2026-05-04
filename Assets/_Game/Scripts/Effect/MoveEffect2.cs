using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveEffect2 : MonoBehaviour
{
    [SerializeField] private float targetZ;
    [SerializeField] private float duration = 0.5f;

    private Tween moveTween;

    private void Move()
    {
        moveTween?.Kill();

        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + transform.forward * targetZ;

        moveTween = transform.DOMove(targetPos, duration)
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void OnEnable()
    {
        Move();
    }

    private void OnDisable()
    {
        moveTween?.Kill();
    }
    
    public void StopTween()
    {
        moveTween?.Kill();
    }
}