using UnityEngine;

namespace Game.Penguin
{
    public class NPCPenguinBrain : MonoBehaviour
    {
        public PenguinAction ChooseAction()
        {
            var dir = Random.insideUnitSphere;
            dir.y = 0;

            var force = Random.Range(0.3f, 1f);

            return new PenguinAction(dir, force);
        }
    }
}