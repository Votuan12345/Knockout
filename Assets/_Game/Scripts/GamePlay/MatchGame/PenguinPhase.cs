using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class PenguinPhase : MonoBehaviour
{
    [SerializeField] private GameObject penguinCamera;
    [SerializeField] private GameObject[] penguins;

    public void EnablePenguins()
    {
        GameManager.Instance.CameraSwitcher.SwitchToCameraPenguin();

        foreach (var p in penguins)
            p.SetActive(true);
    }

    public async UniTask DisablePenguins()
    {
        foreach (var p in penguins)
            p.SetActive(false);

        await UniTask.Yield();
    }

    public async UniTask RunTurn(CancellationToken token)
    {
        await PlanningPhase(token);
        await ExecutePhase(token);
    }

    private async UniTask PlanningPhase(CancellationToken token)
    {
        Debug.Log("Planning phase");
        
        //await Countdown(5, token);
        await UIManager.Instance.InGameUI.StartCountDown(MatchState.TurnPlanning, 5f, 0f);
    }

    private async UniTask ExecutePhase(CancellationToken token)
    {
        Debug.Log("Execute phase");

        await UniTask.Delay(5000, cancellationToken: token);
    }

    private async UniTask Countdown(int seconds, CancellationToken token)
    {
        for (int i = seconds; i > 0; i--)
        {
            Debug.Log($"Turn countdown {i}");
            await UniTask.Delay(1000, cancellationToken: token);
        }
    }
}