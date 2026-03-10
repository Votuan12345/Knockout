using System.Collections.Generic;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using Game.Penguin;
using UnityEngine.InputSystem;

public abstract class ArenaController : MonoBehaviour
{
    [ShowInInspector, ReadOnly] protected ArenaShrinkSystem shrink;
    public ArenaTileGrid Grid;

    public MapId mapId;
    public Transform playerSpawn;
    public List<Transform> npcSpawns;

    protected readonly List<PenguinController> _penguins = new();
    public ArenaShrinkSystem Shrink => shrink;

    public virtual void Init(ArenaShrinkSystem arenaShrinkSystem, IReadOnlyList<PenguinController> penguinNpcs,
        PenguinController pengunPlayer)
    {
        this.shrink = arenaShrinkSystem;
        _penguins.AddRange(penguinNpcs);
        _penguins.Add(pengunPlayer);
    }

    public abstract UniTask OnTurnEnd(int turn, CancellationToken token);
}