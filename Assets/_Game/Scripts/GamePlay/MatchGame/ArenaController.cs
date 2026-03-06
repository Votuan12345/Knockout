using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class ArenaController : MonoBehaviour
{
    public async UniTask ShrinkArena(CancellationToken token)
    {
        Debug.Log("Arena shrinking");

        await UniTask.Delay(3000, cancellationToken: token);
    }

    public async UniTask DestroyPlatforms(CancellationToken token)
    {
        Debug.Log("Final collapse");

        await UniTask.Delay(2000, cancellationToken: token);
    }
}