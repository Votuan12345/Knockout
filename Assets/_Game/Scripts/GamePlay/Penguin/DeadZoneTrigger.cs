using System;
using UnityEngine;

namespace Game.Penguin
{
    public class DeadZoneTrigger : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out PenguinController penguin)) return;
            
            penguin.Kill();
        }
    }
}