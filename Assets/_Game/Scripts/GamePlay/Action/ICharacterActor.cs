using UnityEngine;

public interface ICharacterActor
{
    bool IsPlayer { get; set; }
    Transform Transform { get; }
    bool CanAttack { get; set; }
    StateMachine Fsm { get; }
    void ResetAttack();
    CharacterActionController ActionController { get; }

    void TakeDamage();
}
