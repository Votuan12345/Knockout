using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SuperCannon : MonoBehaviour
{
    [SerializeField] protected Bullet bulletPrefab;
    [SerializeField] protected Transform boosterParent;
    [SerializeField] protected Transform spawnPoint;
    
    private ObjectPool<Bullet> bulletPool;
    private readonly HashSet<Bullet> activeBullets = new HashSet<Bullet>();
    
    private void Awake()
    {
        if (bulletPool == null)
        {
            bulletPool = new ObjectPool<Bullet>(bulletPrefab, boosterParent, 1);
        }
    }

    public void Shoot(Vector3 force)
    {
        if (bulletPool == null)
        {
            bulletPool = new ObjectPool<Bullet>(bulletPrefab, boosterParent, 1);
        }
        
        var bullet = bulletPool.Get();
        bullet.transform.position = spawnPoint.position;
        bullet.transform.rotation = Quaternion.identity;
        
        activeBullets.Add(bullet);
        bullet.OnStop += HandleBulletStop;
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
    
    public void Stop()
    {
        var bullets = new List<Bullet>(activeBullets);

        foreach (var bullet in bullets)
        {
            bullet.Stop();
        }

        activeBullets.Clear();
    }
}
