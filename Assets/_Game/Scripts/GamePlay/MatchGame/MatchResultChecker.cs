using System.Collections.Generic;
using Game.Penguin;
using Sirenix.OdinInspector;
using UnityEngine;

public enum MatchResult
{
    None,
    PlayerWin,
    PlayerLose
}

public class MatchResultChecker : MonoBehaviour
{
    [SerializeField] private List<PenguinNpcController> npcs = new List<PenguinNpcController>();
    [SerializeField] private PenguinPlayerController player;
    
    public MatchResult CheckResult()
    {
        if (!player.IsAlive) return MatchResult.PlayerLose;

        bool checkNpcDead = true;
        
        foreach (var npc in npcs)
        {
            if(!npc.gameObject.activeSelf) continue;
            
            if (npc.IsAlive)
            {
                checkNpcDead = false;
            }
            else npc.gameObject.SetActive(false);
        }
        
        if(checkNpcDead)  return MatchResult.PlayerWin;
        
        return MatchResult.None;
    }

    [Button("Find Penguins")]
    private void FindNpcs()
    {
        npcs.Clear();
        npcs.AddRange(FindObjectsOfType<PenguinNpcController>());
        
        player = FindObjectOfType<PenguinPlayerController>();
    }
}