using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class CharacterPhase : MonoBehaviour
{
    [SerializeField] private IceSpawner iceSpawner;
    
    public async UniTask Run(CancellationToken token)
    {
        iceSpawner.StartSpawning();
        
        await GameplayUIManager.Instance.InGameUI.StartCountDown(MatchState.CharacterCountdown, 12f, 0f);
        
        iceSpawner.StopAll();
        
        GameplayUIManager.Instance.InGameUI.ShowCharacterPhaseUI(false);
    }

    public async UniTask ReturnToCharacter(CancellationToken token)
    {
        GameplayManager.Instance.CameraSwitcher.SwitchToCameraCharacter();
        await Countdown(12, token);
    }

    private async UniTask Countdown(int seconds, CancellationToken token)
    {
        for (int i = seconds; i > 0; i--)
        {
            GameLogger.Log($"Character countdown {i}");
            await UniTask.Delay(1000, cancellationToken: token);
        }
    }
}