using UnityEngine;

public abstract class CharacterAction
{
    protected ICharacterActor actor;
    protected CharacterActionController actionController;
    protected Animator animator;

    protected static readonly int IsAttack = Animator.StringToHash("IsAttack");

    public virtual bool CanInterrupt => true;

    protected CharacterAction(
        ICharacterActor actor,
        CharacterActionController actionController,
        Animator animator)
    {
        this.actor = actor;
        this.actionController = actionController;
        this.animator = animator;
    }

    public virtual void OnEnter() { }
    public virtual void OnUpdate() { }
    public virtual void OnExit() { }
}
