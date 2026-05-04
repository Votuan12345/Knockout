using Cysharp.Threading.Tasks;
using DG.Tweening;
using Game.Penguin;
using UnityEngine;

public class Meteor : MonoBehaviour
{
    [Header("References")] 
    [SerializeField] private GameObject meteorVisual; 

    [SerializeField] private GameObject warningObject;
    [SerializeField] private ExplosionEffect explosionEffect;
    [SerializeField] private Collider hitCollider;
    [SerializeField] private float offectY = 0.05f;
    private bool _hasHit;
    
    public event System.Action<Meteor> OnMeteorHit;
    public event System.Action<PenguinController> OnPenguinHit;
    
    public void ShowWarning(Vector3 groundPos)
    {
        _hasHit = false;
        
        meteorVisual.SetActive(false);
        hitCollider.enabled = false;

        gameObject.SetActive(true);
        
        warningObject.transform.SetParent(null);
        warningObject.transform.position = new Vector3(groundPos.x, groundPos.y + offectY, groundPos.z);
        warningObject.SetActive(true);
    }
    
    public void Launch(Vector3 fromPos, Vector3 targetPos, float duration)
    {
        meteorVisual.SetActive(true);
        hitCollider.enabled = true;

        transform.position = fromPos;

        transform
            .DOMove(targetPos, duration)
            .SetEase(Ease.InQuad)
            .SetLink(gameObject)
            .OnComplete(() => OnReachGround(targetPos));
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (_hasHit) return;
        
        if (other.TryGetComponent<PenguinController>(out var penguin))
        {
            if (!penguin.IsAlive) return;
            
            // Invoke action and Reset Action
            OnPenguinHit?.Invoke(penguin);
            OnPenguinHit = null;
            
            penguin.Kill(false);
            Hit(transform.position);
        }
    }
    
    private void OnReachGround(Vector3 pos)
    {
        if (!_hasHit) Hit(pos);
    }

    private void Hit(Vector3 pos)
    {
        if (_hasHit) return;
        _hasHit = true;
        
        warningObject.transform.SetParent(transform);
        warningObject.SetActive(false);
        
        meteorVisual.SetActive(false);
        hitCollider.enabled = false;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_GrenadeExplosion);
        
        if (explosionEffect != null)
        {
            explosionEffect.gameObject.SetActive(true);
            explosionEffect.Play(pos, () =>
            {
                OnMeteorHit?.Invoke(this);
                OnMeteorHit = null;
            }).Forget();
        }
        else
        {
            OnMeteorHit?.Invoke(this);
            OnMeteorHit = null;
        }
    }

    private void OnDisable()
    {
        transform.DOKill();
        _hasHit = false;
        warningObject.SetActive(false);
        meteorVisual.SetActive(false);
        explosionEffect?.Stop();
        hitCollider.enabled = false;
    }
}