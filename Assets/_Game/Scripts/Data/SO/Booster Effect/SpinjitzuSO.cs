using DG.Tweening;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Spinjitzu", fileName = "SpinjitzuEffect")]
public class SpinjitzuSO : BoosterEffectSO
{
    public float force;
    public float spinDuration;
    
    private Tween _spinTween;
    private Quaternion _originalModelRotation;
    
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        context.Player.EffectState.IsSpinjitzu = true;
        context.Player.EffectState.SpinjitzuForce = force;
        context.Player.GetSpinjitzu.SetForce(force);
        context.Player.gameObject.layer = GameConst.InvisibleLayer;
        context.Player.ApplyEffectVisuals();

        _originalModelRotation = context.Player.Model.localRotation;

        _spinTween?.Kill();
        _spinTween = context.Player.Model
            .DOLocalRotate(new Vector3(0f, -360f, 0f), spinDuration, RotateMode.FastBeyond360)
            .SetEase(Ease.Linear)
            .SetLoops(-1, LoopType.Restart) 
            .SetLink(context.Player.gameObject);
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        _spinTween?.Kill();
        _spinTween = null;
        
        context.Player.Model.localRotation = _originalModelRotation;
        
        context.Player.EffectState.IsSpinjitzu = false;
        context.Player.EffectState.SpinjitzuForce = 0f;
        context.Player.gameObject.layer = GameConst.PlayerLayer;
        context.Player.ApplyEffectVisuals();
    }
}