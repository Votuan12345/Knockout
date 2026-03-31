using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using UnityEngine;

public abstract class ArenaController : MonoBehaviour
{
    public MapId    mapId;
    public Transform playerSpawn;
    public List<Transform> npcSpawns;
    
    [SerializeField] protected PlatformGroup platformGroup;
    
    protected ArenaShrinkSystem _shrink;
    protected readonly List<PenguinController> _penguins = new();
    protected MatchGameController matchGameController;
    
    public ArenaShrinkSystem Shrink       => _shrink;
    public PlatformGroup     PlatformGroup => platformGroup;
    public Vector3           ArenaCenter  => platformGroup.Center;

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

        // Inject ArenaCenter vào NPC AI
        foreach (var npc in npcs)
            if (npc is PenguinNpcController npcCtrl)
                npcCtrl.SetArenaCenter(platformGroup.Center);
    }

    public abstract UniTask OnTurnEnd(int turn, CancellationToken token);
}