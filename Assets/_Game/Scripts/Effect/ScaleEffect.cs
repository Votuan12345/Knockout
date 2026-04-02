using UnityEngine;
using DG.Tweening;

public class ScaleEffect : MonoBehaviour
{
    [Header("Scale Settings")]
    [SerializeField] private float scaleUpMultiplier = 1.2f;
    [SerializeField] private float duration = 0.4f;
    [SerializeField] private Ease easeUp = Ease.OutQuad;
    [SerializeField] private Ease easeDown = Ease.InQuad;

    private Vector3 _originalScale;
    private Sequence _sequence;

    private void Awake()
    {
        _originalScale = transform.localScale;
    }

    private void OnEnable()
    {
        Play();
    }

    private void OnDisable()
    {
        Stop();
    }

    private void Play()
    {
        Stop(); 
        
        Vector3 targetScale = _originalScale * scaleUpMultiplier;

        _sequence = DOTween.Sequence()
            .Append(transform.DOScale(targetScale, duration).SetEase(easeUp))
            .Append(transform.DOScale(_originalScale, duration).SetEase(easeDown))
            .SetLoops(-1, LoopType.Restart) 
            .SetUpdate(true); 
    }

    private void Stop()
    {
        if (_sequence != null && _sequence.IsActive())
        {
            _sequence.Kill();
            _sequence = null;
        }
        
        transform.localScale = _originalScale;
    }
}