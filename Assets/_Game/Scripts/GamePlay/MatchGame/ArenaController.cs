using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;

public abstract class ArenaController : MonoBehaviour
{
    public abstract UniTask OnTurnEnd(int turn, CancellationToken token);
}