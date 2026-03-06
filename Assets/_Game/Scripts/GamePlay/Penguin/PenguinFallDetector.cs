using UnityEngine;

namespace Game.Penguin
{
    public class PenguinFallDetector : MonoBehaviour
    {
        [SerializeField] private float deathY = -10f;

        private PenguinController _penguin;

        private void Awake()
        {
            _penguin = GetComponent<PenguinController>();
        }

        private void Update()
        {
            if (!_penguin.IsAlive) return;

            if (transform.position.y < deathY)
            {
                _penguin.Kill();
                gameObject.SetActive(false);
            }
        }
    }
}