using System;
using System.Collections;
using System.Collections.Generic;
using Game.Penguin;
using UnityEngine;

public class SuperCannon : MonoBehaviour
{
    [SerializeField] protected Bullet bulletPrefab;
    [SerializeField] protected Transform boosterParent;
    [SerializeField] protected Transform spawnPoint;
    [SerializeField] private GameObject shootVfx;
    [SerializeField] private ExplosionEffect explosionPrefab;
    [SerializeField] private Transform explosionParent;

    private ObjectPool<ExplosionEffect> _explosionPool;
    private ObjectPool<Bullet> bulletPool;
    private PenguinController  _owner;
    private readonly HashSet<Bullet> activeBullets = new HashSet<Bullet>();

    private void Awake()
    {
        bulletPool = new ObjectPool<Bullet>(bulletPrefab, boosterParent, 1);
        _explosionPool = new ObjectPool<ExplosionEffect>(explosionPrefab, explosionParent, 1);
    }
    
    public void Init(PenguinController owner)
    {
        _owner = owner;
    }
    
    public void Shoot(Vector3 force)
    {
        var bullet = bulletPool.Get();
        bullet.transform.position = spawnPoint.position;
        bullet.transform.rotation = transform.rotation;

        activeBullets.Add(bullet);
        bullet.OnHit += HandleBulletHit;
        bullet.OnStop += HandleBulletStop;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_Shoot);
        shootVfx.SetActive(true);
        bullet.AddForce(force);
    }

    private void HandleBulletStop(Bullet bullet)
    {
        if (bullet != null)
        {
            bulletPool.Release(bullet);
            activeBullets.Remove(bullet);
        }
    }

    private void HandleBulletHit(Bullet bullet, Vector3 hitPos, PenguinController penguinHit)
    {
        if (penguinHit != null)
        {
            penguinHit.RegisterHit(_owner);
        }
        
        var effect = _explosionPool.Get();
        effect.Play(hitPos, () => _explosionPool.Release(effect)).Forget();
    }

    public void Stop()
    {
        if (activeBullets.Count == 0) return;

        var bullets = new List<Bullet>(activeBullets);

        foreach (var bullet in bullets)
        {
            bullet.Stop();
        }

        activeBullets.Clear();
    }
}