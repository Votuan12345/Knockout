using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

public class BoosterContext
{
    public PenguinPlayerController Player;
    public System.Collections.Generic.IReadOnlyList<PenguinNpcController> Npcs;
    public ArenaController Arena;
    public ArenaShrinkSystem ShrinkSystem;
}

public abstract class BoosterEffectSO : ScriptableObject
{
    public abstract void Apply(BoosterContext context);

    public abstract void OnTurnActive(BoosterContext context);

    public abstract void OnRemove(BoosterContext context, bool animated);
}