using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using UnityEngine;
using Random = UnityEngine.Random;

public abstract class ArenaController : MonoBehaviour
{
    public MapId mapId;
    public List<Transform> spawnPoints = new List<Transform>();
    public float groundY;

    [SerializeField] protected PlatformGroup platformGroup;
    
    protected ArenaShrinkSystem _shrink;
    protected readonly List<PenguinController> _penguins = new();
    protected MatchGameController matchGameController;

    public ArenaShrinkSystem Shrink => _shrink;
    public PlatformGroup PlatformGroup => platformGroup;
    public Vector3 ArenaCenter => platformGroup.Center;
    
    public event System.Action OnArenaStart;
    public event System.Action OnArenaEnd;

    public virtual void Init(
        MatchGameController matchGameController,
        ArenaShrinkSystem shrinkSystem,
        IReadOnlyList<PenguinController> npcs,
        PenguinController player)
    {
        this.matchGameController = matchGameController;
        _shrink = shrinkSystem;
        _penguins.AddRange(npcs);
        _penguins.Add(player);

        foreach (var penguinNpc in npcs)
        {
            var npc = penguinNpc as PenguinNpcController;
            if (npc != null) npc.SetArenaCenter(ArenaCenter);
        }
    }

    public abstract bool CheckShinkMap(int turn);

    public async UniTask OnTurnEnd(int turn, CancellationToken token)
    {
        OnArenaStart?.Invoke();
        await HandleTurnEnd(turn, token);
        OnArenaEnd?.Invoke();
    }

    protected abstract UniTask HandleTurnEnd(int turn, CancellationToken token);
    
    public virtual void OverrideBotBehaviors(
        IReadOnlyList<PenguinNpcController> aliveNpcs) { }
    
    public List<Transform> Shuffle(List<Transform> source)
    {
        if (source == null || source.Count <= 1)
            return source;

        var result = new List<Transform>(source); // clone list

        for (int i = result.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (result[i], result[j]) = (result[j], result[i]); // swap
        }

        return result;
    }
}