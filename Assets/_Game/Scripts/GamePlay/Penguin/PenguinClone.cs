using Cysharp.Threading.Tasks;
using Game.Penguin;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PenguinClone : MonoBehaviour
{
    [SerializeField] private PlayerSkinManager playerArrowManager;
    [SerializeField] private PlayerSkinManager playerModelPenguinManager;
    [SerializeField] private PenguinForceComponent force;

    private Rigidbody _rb;
    private PenguinPlayerController _owner;
    private bool _isActive;

    public PenguinForceComponent ForceComponent => force;
    
    public event System.Action<PenguinClone> OnKilled;
    
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        
        playerArrowManager.Init();
        playerModelPenguinManager.Init();
    }

    public void ResetPenguin(PenguinPlayerController owner, Vector3 spawnPos)
    {
        _isActive = true;
        
        _owner = owner;
        
        transform.position = spawnPos;
        transform.rotation = owner.transform.rotation;
        
        _rb.position = spawnPos;
        _rb.rotation = owner.transform.rotation;
        
        force.SetTier(_owner.ForceComponent.CurrentTier);
        ShowArrow(true);
    }
    
    public void EnterTweenMode()
    {
        if (_rb == null) return;

        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        _rb.isKinematic = true;
        _rb.useGravity = false;
        _rb.interpolation = RigidbodyInterpolation.None;
    }

    public void ExitTweenMode()
    {
        if (_rb == null) return;

        _rb.position = transform.position;
        _rb.rotation = transform.rotation;

        _rb.isKinematic = false;
        _rb.useGravity = true;
        _rb.interpolation = RigidbodyInterpolation.Interpolate;

        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;
    }
    
    public void Launch()
    {
        Vector3 dir = _owner.transform.forward;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.001f)
        {
            dir.Normalize();
            float impulse = force.CurrentForce
                            * (_owner.Rigidbody.mass / _owner.MassOrigin);
            _rb.AddForce(dir * impulse, ForceMode.Impulse);
        }
    }
    
    public virtual void ShowArrow(bool show)
    {
        if (!_isActive) return;
        if (force.Arrow.gameObject.activeSelf == show) return;

        force.Arrow.gameObject.SetActive(show);
    }
    
    public void Kill(bool animated = true)
    {
        if (!_isActive) return;
        _isActive = false;

        _rb.velocity = Vector3.zero;
        _rb.angularVelocity = Vector3.zero;

        if (animated && _owner != null)
        {
            _owner.PlayPenguinCloneHideEffect(transform.position);
        }
        
        OnKilled?.Invoke(this);
        OnKilled = null;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!_isActive) return;
        if (!collision.gameObject.TryGetComponent<PenguinController>(out var other)) return;
        if (other == _owner) return;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_bodyCollide);
        
        if (collision.contacts.Length > 0)
        {
            ContactPoint contact = collision.contacts[0];
            Vector3 hitPoint = contact.point;
                
            GameplayManager.Instance.ShowHitEffect(hitPoint, 0.1f).Forget();
        }
        
        other.RegisterHit(_owner);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isActive) return;
        if (other.CompareTag(GameConst.DeadZoneTag))
        {
            Kill();
        }
    }

    private void OnDisable() => _isActive = false;
}