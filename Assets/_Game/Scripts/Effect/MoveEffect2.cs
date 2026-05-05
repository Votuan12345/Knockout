using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveEffect2 : MonoBehaviour
{
    [SerializeField] private float targetX;
    [SerializeField] private float targetZ;
    [SerializeField] private float duration = 0.5f;

    private Tween moveTween;

    private void Move()
    {
        moveTween?.Kill();

        Vector3 localTarget = new Vector3(
            transform.localPosition.x + targetX,  
            transform.localPosition.y,             
            transform.localPosition.z + targetZ    
        );

        moveTween = transform
            .DOLocalMove(localTarget, duration)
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