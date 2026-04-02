using System;
using UnityEngine;

namespace Game.Penguin
{
    public class DeadZoneTrigger : MonoBehaviour
    {
        private Collider _collider;

        private void Awake()
        {
            _collider = GetComponent<Collider>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.TryGetComponent(out PenguinController penguin)) return;
            if (!penguin.IsAlive) return;
            
            penguin.Kill();
        }
    }
}