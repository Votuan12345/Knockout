using UnityEngine;
using Game.Penguin;

public class TurnManager : MonoBehaviour
{
    public void ExecuteTurn(PlayerPenguinInputBridge player, NPCPenguinBrain[] npcs)
    {
        var action = player.GetAction();
        player.GetComponent<PenguinController>().ExecuteAction(action);

        foreach (var npc in npcs)
        {
            var a = npc.ChooseAction();
            npc.GetComponent<PenguinController>().ExecuteAction(a);
        }
    }
}