using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct PlayerArrow
{
    public ArrowSkinDataSO so;
    public Material material;
}

public class PlayerArrowSkinManager : MonoBehaviour
{
    [SerializeField] private List<PlayerArrow> _arrows = new List<PlayerArrow>();
    [SerializeField] private Renderer ren;
    
    private readonly Dictionary<string, PlayerArrow> arrowMap = new Dictionary<string, PlayerArrow>();
    private PlayerArrow currentPlayerArrow;
    private bool isInitialized = false;

    private void OnEnable()
    {
        Init();
    }

    public void Init()
    {
        if (isInitialized) return;
        isInitialized = true;
        
        foreach (var a in _arrows)
        {
            if(arrowMap.ContainsKey(a.so.Id)) continue;
            arrowMap.Add(a.so.Id, a);
        }

        var arrowSkinId = DataManager.Instance.PlayerData.EquippedArrowSkinId;
        if (arrowMap.ContainsKey(arrowSkinId))
        {
            ChangeArrow(arrowSkinId);
        }
    }

    public void ChangeArrow(string id)
    {
        var  arrow = arrowMap[id];

        if (currentPlayerArrow.so != null)
        {
            if (currentPlayerArrow.so.Id == arrow.so.Id) return;
        }
        
        ren.sharedMaterial = arrow.material;
        currentPlayerArrow = arrow;
    }
}
