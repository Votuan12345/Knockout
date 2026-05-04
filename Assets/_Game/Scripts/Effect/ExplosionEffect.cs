using Cysharp.Threading.Tasks;
using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    [SerializeField] private ParticleSystem particle;
    [SerializeField] private float duration = 1f;

    public async UniTaskVoid Play(Vector3 position, System.Action callback = null)
    {
        transform.position = position;
        particle.Play(true);

        await UniTask.Delay(
            System.TimeSpan.FromSeconds(duration),
            cancellationToken: destroyCancellationToken);

        particle.Stop(true);
        gameObject.SetActive(false);
        
        callback?.Invoke();
    }

    public void Stop()
    {
        particle.Stop(true);
    }
}