using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using DG.Tweening;
using UnityEngine;

public class JellySpawner : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private Jelly       jellyPrefab;
    [SerializeField] private int         jellyCount     = 2;
    [SerializeField] private float       moveToNewPosDuration = 0.5f;
    [SerializeField] private List<Transform> startPoints = new List<Transform>();
    
    [Header("Spawn Bounds")]
    [SerializeField] private Platform    platform;

    private readonly List<Jelly> _jellies = new();

    // =============================================
    // Init — spawn lúc đầu
    // =============================================

    public void Init()
    {
        for (int i = 0; i < jellyCount; i++)
        {
            var jelly = Instantiate(jellyPrefab, transform);
            jelly.gameObject.SetActive(true);
            _jellies.Add(jelly);
            jelly.transform.position = startPoints[i].position;
        }
    }

    // =============================================
    // Mỗi turn: random vị trí mới
    // =============================================

    public async UniTask RandomizePositions(CancellationToken token)
    {
        var tasks = new UniTask[_jellies.Count];

        for (int i = 0; i < _jellies.Count; i++)
            tasks[i] = MoveJellyToRandom(_jellies[i], token);

        await UniTask.WhenAll(tasks);
    }

    private async UniTask MoveJellyToRandom(Jelly jelly, CancellationToken token)
    {
        Vector3 newPos = GetRandomPositionOnPlatform(1.5f);

        if (!jelly.gameObject.activeSelf)
        {
            jelly.transform.position = newPos;
            jelly.transform.localScale = jelly.OriginalScale / 100f;
            jelly.gameObject.SetActive(true);
        }
        else
        {
            jelly.gameObject.SetActive(false);
            jelly.transform.position = newPos;
            jelly.transform.localScale = jelly.OriginalScale / 100f;
            
            await UniTask.Delay(500, cancellationToken: token);
            jelly.gameObject.SetActive(true);
        }
        
        await jelly.transform.DOScale(jelly.OriginalScale, moveToNewPosDuration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true)
            .ToUniTask(cancellationToken: token);
    }

    // =============================================
    // Random vị trí trên platform
    // =============================================

    private Vector3 GetRandomPositionOnPlatform(float padding = 1f)
    {
        Bounds bounds = platform.GetCurrentBounds();
        
        float x = Random.Range(bounds.min.x + padding, bounds.max.x - padding);
        float z = Random.Range(bounds.min.z + padding, bounds.max.z - padding);

        return new Vector3(x, 0f, z);
    }

    // =============================================
    // Restart
    // =============================================

    public void Restart()
    {
        foreach (var jelly in _jellies)
            jelly.gameObject.SetActive(false);
    }
}