using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class CharacterPhase : MonoBehaviour
{
    public async UniTask Run(CancellationToken token)
    {
        GameManager.Instance.CameraSwitcher.SwitchToCameraCharacter();

        //await Countdown(12, token);
        await UIManager.Instance.InGameUI.StartCountDown(MatchState.CharacterCountdown, 12f, 0f);
        UIManager.Instance.InGameUI.ShowCharacterPhaseUI(false);
    }

    public async UniTask ReturnToCharacter(CancellationToken token)
    {
        GameManager.Instance.CameraSwitcher.SwitchToCameraCharacter();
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