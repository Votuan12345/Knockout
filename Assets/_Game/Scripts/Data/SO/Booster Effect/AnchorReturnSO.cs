using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Penguin;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Anchor Return", fileName = "Anchor_ReturnEffect")]
public class AnchorReturnSO : BoosterEffectSO
{
    [SerializeField] private float teleportDelay = 0.3f;
    
    private bool telePort;
    private Sequence effectSequence;
    
    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        var anchor = context.Player.GetAnchor;
        
        context.Player.EffectState.IsAnchorReturn = true;
        anchor.SetEndPoint(context.Player.transform);
        anchor.transform.position = context.Player.transform.position;
        context.Player.ApplyEffectVisuals();
        
        effectSequence?.Kill();
        effectSequence = DOTween.Sequence();
        
        float endY1 = context.Player.transform.position.y + 2.5f;
        float endY2 = context.Player.transform.position.y;
        
        effectSequence.Append(anchor.transform.DOMoveY(endY1, 0.3f)
            .SetEase(Ease.OutSine));
        effectSequence.Append(anchor.transform.DOMoveY(endY2, 0.3f).SetEase(Ease.InSine));
        
        telePort = false;
    }

    public override void OnTurnActive(BoosterContext context)
    {
        
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
        if (telePort) return;
        telePort = true;
        
        effectSequence?.Kill();
        context.Player.EffectState.IsAnchorReturn = false;
        context.Player.GetAnchor.ResetEndPoint();
        context.Player.ApplyEffectVisuals();
        TeleportToAnchor(context.Player, context.Player.GetAnchor).Forget();
    }
    
    private async UniTaskVoid TeleportToAnchor(
        PenguinPlayerController player,
        Anchor anchor)
    {
        Vector3 anchorPos = anchor.transform.position;
        
        player.gameObject.SetActive(false);

        await UniTask.Delay(
            System.TimeSpan.FromSeconds(teleportDelay),
            ignoreTimeScale: true,
            cancellationToken: player.destroyCancellationToken
        );
        
        GameplayManager.Instance.SetDampingPenguinCamera(Vector3.zero);

        var rb = player.Rigidbody;
        rb.velocity        = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.transform.position = anchorPos;
        
        await UniTask.NextFrame(
            cancellationToken: player.destroyCancellationToken);
        
        if (!player.IsAlive)
            player.ReviveReset();

        player.gameObject.SetActive(true);
        GameplayManager.Instance.ResetCameraPenguinCamera();

        GameLogger.Log("[AnchorReturn] Teleported back");
    }
}