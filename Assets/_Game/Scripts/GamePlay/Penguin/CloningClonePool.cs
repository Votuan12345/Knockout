using System.Collections.Generic;
using Game.Penguin;
using Game.Player;
using UnityEngine;

public class CloningClonePool : MonoBehaviour
{
    [Header("Penguin Clone")]
    [SerializeField] private PenguinClone clonePrefab;
    [SerializeField] private Transform poolParent;
    
    [Header("Smoke Effect")]
    [SerializeField] private ExplosionEffect smokeEffectPrefab;
    [SerializeField] private Transform smokeEffectParent;
    [SerializeField] private float offsetY = 0.585f;
    
    private ObjectPool<PenguinClone> _penguinClonePool;
    private ObjectPool<ExplosionEffect> _smokeEffectPool;
    
    private readonly List<PenguinClone> _activeClones = new();
    
    public void Init(int poolSize)
    {
        _penguinClonePool = new ObjectPool<PenguinClone>(clonePrefab, poolParent, poolSize);
        _smokeEffectPool = new ObjectPool<ExplosionEffect>(smokeEffectPrefab, smokeEffectParent);
    }

    public void PlaySmokeEffect(Vector3 position)
    {
        var smokeEffect = _smokeEffectPool.Get();
        var pos = new Vector3(position.x, position.y + offsetY, position.z);
        smokeEffect.Play(pos, () => _smokeEffectPool.Release(smokeEffect)).Forget();
    }
    
    public PenguinClone GetPenguinClone()
    {
        var clone = _penguinClonePool.Get();
        clone.OnKilled += ReturnPenguinClone;
        _activeClones.Add(clone);
        return clone;
    }
    
    public void ReturnPenguinClone(PenguinClone clone)
    {
        _activeClones.Remove(clone);
        _penguinClonePool.Release(clone);
    }

    public void ReturnAllPenguinClone(bool animated)
    {
        for (int i = _activeClones.Count - 1; i >= 0; i--)
        {
            _activeClones[i].Kill(animated);
        }
        
        _activeClones.Clear();
    }
}