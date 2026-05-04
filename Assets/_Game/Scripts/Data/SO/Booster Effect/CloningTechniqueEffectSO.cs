using System.Collections.Generic;
using DG.Tweening;
using Game.Penguin;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Cloning Technique",
    fileName = "Cloning_TechniqueEffect")]
public class CloningTechniqueEffectSO : BoosterEffectSO
{
    [SerializeField] private float sideOffset = 1.5f;
    
    private Sequence effectSequence;
    private readonly List<PenguinClone> activeClones = new();
    
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        var player = context.Player;
        player.EffectState.IsCloningTechnique = true;
        
        Vector3 right = player.transform.right;

        float[] offsets = { -sideOffset, sideOffset };
        int count = Mathf.Min(player.GetCloneCount(), offsets.Length);
        
        effectSequence?.Kill();
        activeClones.Clear();
        
        Vector3[] spawnPoints = new Vector3[count];
        
        for (int i = 0; i < count; i++)
        {
            Vector3 spawnPos = player.transform.position + right * offsets[i];
            spawnPoints[i] = spawnPos;
            
            var clone = player.GetClone();
            activeClones.Add(clone);
            
            clone.ResetPenguin(player, player.transform.position);
            clone.EnterTweenMode();
        }
        
        effectSequence = DOTween.Sequence();
        effectSequence.AppendInterval(0.1f);
        
        for (int i = 0; i < count; i++)
        {
            effectSequence.Join(
                activeClones[i].transform.DOMove(spawnPoints[i], 0.4f)
                    .SetEase(Ease.OutSine)
                    .SetLink(activeClones[i].gameObject)
            );
        }
        
        effectSequence.OnComplete(() =>
        {
            foreach (var clone in activeClones)
            {
                clone.ExitTweenMode();
            }
        });
        
        GameLogger.Log("[CloningTechnique] Spawned clones");
    }

    public override void OnTurnActive(BoosterContext context)
    {
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        effectSequence?.Kill();
        context.Player.ReturnAllClones(animated);
        activeClones.Clear();
        context.Player.EffectState.IsCloningTechnique = false;
    }
}