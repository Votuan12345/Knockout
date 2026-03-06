using UnityEngine;

public enum MatchResult
{
    None,
    PlayerWin,
    PlayerLose
}

public class MatchResultChecker : MonoBehaviour
{
    public MatchResult CheckResult()
    {
        return MatchResult.None;
    }
}