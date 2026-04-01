using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using Game.Penguin;
using UnityEngine;

public class Portal : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float teleportDelay  = 0.3f;
    [SerializeField] private float cooldown       = 0.25f;
    [SerializeField] private Transform telePoint;
    
    [Header("Visual")]
    [SerializeField] private Animator     animator;
    //[SerializeField] private ParticleSystem teleportEffect;
    
    private Collider _collider;
    private Vector3 originalPos;
    
    private static readonly int ActiveHash   = Animator.StringToHash("Active");
    private static readonly int DeactiveHash = Animator.StringToHash("Deactive");

    public Vector3 TelePoint => telePoint.position;
    public Portal   LinkedPortal { get; private set; }
    public bool     IsActive     { get; private set; } = true;
    public int      GroupId      { get; private set; } 

    private bool    _onCooldown  = false;
    private CancellationTokenSource _cts;

    // =============================================
    // Init
    // =============================================

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        originalPos = transform.position;
    }

    public void Init(Portal linkedPortal, int groupId)
    {
        LinkedPortal = linkedPortal;
        GroupId      = groupId;
    }

    // =============================================
    // Trigger
    // =============================================

    private void OnTriggerEnter(Collider other)
    {
        if (!IsActive || _onCooldown)              return;
        if (LinkedPortal == null)                  return;
        if (!LinkedPortal.IsActive)                return;

        if (!other.TryGetComponent<PenguinController>(out var penguin)) return;
        if (!penguin.IsAlive)                      return;

        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();
        
        TeleportPenguin(penguin, _cts.Token).Forget();
    }

    private async UniTaskVoid TeleportPenguin(PenguinController penguin, CancellationToken token)
    {
        _onCooldown                   = true;
        LinkedPortal._onCooldown      = true; 
        _collider.enabled = false;
        
        //teleportEffect?.Play();
        
        penguin.gameObject.SetActive(false);

        await UniTask.Delay(
            System.TimeSpan.FromSeconds(teleportDelay),
            ignoreTimeScale: true,
            cancellationToken: token
        );
        
        GameplayManager.Instance.SetDampingPenguinCamera(Vector3.zero);
        
        var rb       = penguin.Rigidbody;
        rb.transform.position =  LinkedPortal.TelePoint;
        
        //rb.velocity  = Vector3.zero;
        //rb.MovePosition(LinkedPortal.transform.position);
        
        await UniTask.NextFrame(cancellationToken: token);
        
        penguin.gameObject.SetActive(true);
        GameplayManager.Instance.ResetCameraPenguinCamera();
        
        //LinkedPortal.teleportEffect?.Play();
        
        await UniTask.Delay(
            System.TimeSpan.FromSeconds(cooldown),
            ignoreTimeScale: true,
            cancellationToken: token
        );

        _onCooldown              = false;
        LinkedPortal._onCooldown = false;
        _collider.enabled = true;
    }

    // =============================================
    // Deactivate (khi khu vực bị xóa)
    // =============================================

    public async UniTask Deactivate(float duration, CancellationToken token)
    {
        IsActive = false;

        // Báo portal đối diện biến mất
        if (LinkedPortal != null && LinkedPortal.IsActive)
            await LinkedPortal.DeactivateLinked(token);

        //animator?.SetTrigger(DeactiveHash);
        await transform
            .DOMoveY(transform.position.y - 8f, duration)
            .SetEase(Ease.InCubic)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);

        gameObject.SetActive(false);
    }

    /// <summary>
    /// Portal đối diện bị xóa → portal này cũng biến mất
    /// </summary>
    public async UniTask DeactivateLinked(CancellationToken token)
    {
        IsActive = false;

        //?.SetTrigger(DeactiveHash);

        await transform
            .DOMoveY(transform.position.y - 8f, 0.6f)
            .SetEase(Ease.InCubic)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);

        gameObject.SetActive(false);
    }

    // =============================================
    // Restart
    // =============================================

    public void Restart()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts        = null;

        IsActive    = true;
        _onCooldown = false;
        transform.localScale = Vector3.one;
        transform.position = originalPos;
        gameObject.SetActive(true);

        //animator?.SetTrigger(ActiveHash);
    }

    private void OnDestroy()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }
}