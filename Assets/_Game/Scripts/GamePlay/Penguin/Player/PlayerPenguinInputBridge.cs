using UnityEngine;
using Game.Input;

namespace Game.Penguin
{
    public class PlayerPenguinInputBridge : MonoBehaviour
    {
        [SerializeField] private PlayerInputHandler input;
        [SerializeField] private PenguinController penguin;

        public PenguinAction GetAction()
        {
            var swipe = input.SwipeLook;

            var direction = new Vector3(swipe.x, 0, swipe.y);
            var force = swipe.magnitude;

            return new PenguinAction(direction, force);
        }
    }
}