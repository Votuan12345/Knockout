using System;
using System.Collections.Generic;
using Game.Penguin;
using Sirenix.OdinInspector;
using UnityEngine;

public class MapManager : MonoBehaviour
{
    [SerializeField] private MapDatabase mapDatabase;
    [SerializeField] private List<PenguinNpcController> penguinNpcs;
    [SerializeField] private PenguinPlayerController penguinPlayer;
    [SerializeField] private Transform mapSpawnPoint;
    
    private ArenaController currentMap;
    private readonly List<PenguinNpcController> currentPenguinNpcs = new List<PenguinNpcController>();
    public ArenaController CurrentMap => currentMap;
    public IReadOnlyList<PenguinNpcController> PenguinNpcs => currentPenguinNpcs;
    public PenguinPlayerController PenguinPlayer => penguinPlayer;
    
    public void SpawnMap(MapId mapId)
    {
        var mapPrefab = mapDatabase.GetMap(mapId);
        currentPenguinNpcs.Clear();

        if (mapPrefab == null)
        {
            GameLogger.LogError($"Map {mapId} not found");
            return;
        }

        currentMap = Instantiate(mapPrefab, mapSpawnPoint);
        currentMap.transform.localPosition = Vector3.zero;
        currentMap.transform.localRotation = Quaternion.identity;
        
        int playerCount = GameManager.Instance.GetPlayerCountByCurrentLevel();

        // npcCount = playerCount - 1 (trừ player penguin)
        int npcCount = Mathf.Clamp(playerCount - 1, 0, penguinNpcs.Count);

        if (playerCount > currentMap.spawnPoints.Count)
            GameLogger.LogWarning($"PlayerCount ({playerCount}) > spawn points ({currentMap.spawnPoints.Count})");

        var spawnPoints = currentMap.Shuffle(currentMap.spawnPoints);
        
        for (int i = 0; i < penguinNpcs.Count; i++)
        {
            var p = penguinNpcs[i];

            if (i < npcCount && i < spawnPoints.Count)
            {
                p.transform.position = spawnPoints[i].position;
                p.transform.rotation = spawnPoints[i].rotation;
                p.gameObject.SetActive(false);
                currentPenguinNpcs.Add(p);
            }
            else
            {
                // hide npc penguin thừa
                p.gameObject.SetActive(false);
            }
        }
        
        // spawn Player
        int playerSpawnIdx = Mathf.Min(npcCount, spawnPoints.Count - 1);
        penguinPlayer.transform.position = spawnPoints[playerSpawnIdx].position;
        penguinPlayer.transform.rotation = spawnPoints[playerSpawnIdx].rotation;
        penguinPlayer.gameObject.SetActive(false);
    }
    [Button("Find Penguin")]
    private void FindPenguin()
    {
        penguinPlayer = FindObjectOfType<PenguinPlayerController>(true);
        
        penguinNpcs.Clear();
        penguinNpcs.AddRange(FindObjectsOfType<PenguinNpcController>(true));
    }
}