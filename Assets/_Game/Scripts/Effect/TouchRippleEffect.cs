using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TouchRippleEffect : MonoBehaviour
{
    [SerializeField] private GameObject rippleEffectPrefab;
    [SerializeField] private int count = 2;
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float delay = 0.3f;
    
    private List<Transform> _rippleObjects = new List<Transform>();
    
    private Sequence effectSequence;
    
    private void Effect()
    {
        while (_rippleObjects.Count < count)
        {
            var obj = Instantiate(rippleEffectPrefab, transform);
            obj.transform.position = Vector3.zero;
            obj.SetActive(false);
            
            _rippleObjects.Add(obj.transform);
        }
        
        effectSequence?.Kill();
        effectSequence = DOTween.Sequence();

        foreach (var obj in _rippleObjects)
        {
            
        }
    }
}