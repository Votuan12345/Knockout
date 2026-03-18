using Game.Player;
using UnityEngine;

public class CharacterActionController
{
    protected CharacterAction _currentAction;
    protected ICharacterActor actor;

    public CharacterAction CurrentAction => _currentAction;

    public CharacterActionController(PlayerController actor)
    {
        this.actor = actor;
    }

    public virtual void Tick()
    {
        _currentAction?.OnUpdate();
    }

    public virtual void EndCurrent()
    {
        _currentAction?.OnExit();
        _currentAction = null;
    }

    public virtual void TryStart(CharacterAction action)
    {
        if (_currentAction != null && !_currentAction.CanInterrupt)
            return;

        if (_currentAction == action)
            return;

        _currentAction?.OnExit();
        _currentAction = action;
        _currentAction.OnEnter();
    }
}
