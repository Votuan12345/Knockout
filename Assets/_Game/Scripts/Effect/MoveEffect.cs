using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveEffect : MonoBehaviour
{
    [SerializeField] private Vector3 target;
    [SerializeField] private float duration = 0.5f;

    private Tween moveTween;

    private void Move()
    {
        moveTween?.Kill();
        var endPos = transform.position + target;

        moveTween = transform.DOMove(endPos, duration)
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
}
