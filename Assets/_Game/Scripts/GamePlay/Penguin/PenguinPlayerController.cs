using System;

namespace Game.Penguin
{
    public class PenguinPlayerController : PenguinController
    {
        private void OnEnable()
        {
            GameplayManager.Instance.OnTierChange += force.SetTier;
        }

        private void OnDisable()
        {
            GameplayManager.Instance.OnTierChange -= force.SetTier;
        }
    }
}