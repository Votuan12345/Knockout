using System;

namespace Game.Penguin
{
    public class PenguinPlayerController : PenguinController
    {
        private void OnEnable()
        {
            GameManager.Instance.OnTierChange += force.SetTier;
        }

        private void OnDisable()
        {
            GameManager.Instance.OnTierChange -= force.SetTier;
        }
    }
}