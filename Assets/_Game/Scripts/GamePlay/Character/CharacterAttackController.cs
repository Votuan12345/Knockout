using UnityEngine;

public class CharacterAttackController : MonoBehaviour
{
    [SerializeField] protected float HorizontalForce = 150f;
    [SerializeField] protected GameObject attackEffect;
    
    protected AttackExecutor attack;
    protected ICharacterActor actor;
    protected Transform actorTransform;

    public virtual void Init(ICharacterActor actor, Transform actorTransform)
    {
        this.actor = actor;
        this.actorTransform = actorTransform;

        attack = new AttackExecutor(actorTransform);
    }

    public virtual void SetAttackSource(IAttackSource source)
    {
        attack.SetAttackSource(source);
    }

    // Animation Event
    public virtual void Anim_OnAttack()
    {
        attack.PerformAttack(CreateHitInfo());
    }
    
    public virtual void ShowAttackEffect(bool isShow)
    {
        if(attackEffect != null) attackEffect.SetActive(isShow);
    }

    protected virtual HitInfo CreateHitInfo()
    {
        return new HitInfo(
            actorTransform.forward,
            HorizontalForce,
            actor
        );
    }
}
