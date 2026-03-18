
public class NpcAttackSource : IAttackSource
{
    private AttackTrigger attackTrigger;
    public NpcAttackSource(AttackTrigger attackTrigger)
    {
        this.attackTrigger = attackTrigger;
    }

    public AttackTrigger AttackTrigger => attackTrigger;
}