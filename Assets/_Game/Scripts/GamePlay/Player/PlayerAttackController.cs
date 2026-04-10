using UnityEngine;

public class PlayerAttackController : CharacterAttackController
{
    [SerializeField] private float range;
    [SerializeField] private float angle;
    [SerializeField] private LayerMask targetLayer;
    
    private PlayerAttackExecutor playerAttack;
    public IConeAttackSource CurrentConeSource => playerAttack?.CurrentSource;

    public override void Init(ICharacterActor actor, Transform actorTransform)
    {
        base.Init(actor, actorTransform);
        playerAttack = new PlayerAttackExecutor(actorTransform);
        playerAttack.SetAttackSource(new PlayerAttackSource(actorTransform, range, angle, targetLayer));
    }

    public override void Anim_OnAttack()
    {
        playerAttack.PerformAttack(CreateHitInfo());
        ShowAttackEffect(true);
    }
}
