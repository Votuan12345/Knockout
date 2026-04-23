using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Booster/Effects/Shuffle", fileName = "ShuffleEffect")]
public class ShuffleEffectSO : BoosterEffectSO
{
    [SerializeField] private float teleportDelay = 0.3f;

    public override void Apply(BoosterContext context)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        ShufflePositions(context).Forget();
    }

    public override void OnTurnActive(BoosterContext context)
    {
    }

    public override void OnRemove(BoosterContext context, bool animated)
    {
    }

    // =============================================
    // Internal
    // =============================================

    private async UniTaskVoid ShufflePositions(BoosterContext context)
    {
        var alivePenguins = new List<PenguinController>();

        if (context.Player.IsAlive)
            alivePenguins.Add(context.Player);

        foreach (var npc in context.Npcs)
            if (npc.IsAlive)
                alivePenguins.Add(npc);

        if (alivePenguins.Count < 2) return;

        var positions = new List<Vector3>();
        foreach (var p in alivePenguins)
            positions.Add(p.transform.position);

        positions = ShuffleList(positions, alivePenguins);

        foreach (var p in alivePenguins)
            p.gameObject.SetActive(false);

        await UniTask.Delay(
            System.TimeSpan.FromSeconds(teleportDelay),
            ignoreTimeScale: true,
            cancellationToken: context.Player.destroyCancellationToken);

        GameplayManager.Instance.SetDampingPenguinCamera(Vector3.zero);

        for (int i = 0; i < alivePenguins.Count; i++)
        {
            var penguin = alivePenguins[i];
            var rb = penguin.Rigidbody;

            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.transform.position = positions[i];
        }

        await UniTask.NextFrame(
            cancellationToken: context.Player.destroyCancellationToken);

        foreach (var p in alivePenguins)
            p.gameObject.SetActive(true);

        GameplayManager.Instance.ResetCameraPenguinCamera();

        GameLogger.Log($"[Shuffle] Shuffled {alivePenguins.Count} penguins");
    }
    
    private static List<Vector3> ShuffleList(
        List<Vector3> positions,
        List<PenguinController> penguins)
    {
        var result = new List<Vector3>(positions);
        int maxAttempts = 5;

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            // Fisher-Yates shuffle
            for (int i = result.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (result[i], result[j]) = (result[j], result[i]);
            }
            
            bool valid = true;
            for (int i = 0; i < result.Count; i++)
            {
                if (result[i] == positions[i])
                {
                    valid = false;
                    break;
                }
            }

            if (valid) break;
        }

        return result;
    }
}