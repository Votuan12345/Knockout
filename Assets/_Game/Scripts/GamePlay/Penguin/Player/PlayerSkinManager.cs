using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class PlayerSkinManager : MonoBehaviour
{
    [SerializeField] private List<SkinStruct> _skinStructs = new List<SkinStruct>();
    [SerializeField] private Renderer ren;
    [SerializeField] private SkinType skinType;
    
    private readonly Dictionary<string, SkinStruct> skinMap = new Dictionary<string, SkinStruct>();
    private SkinStruct currentPlayerSkin;
    private bool isInitialized = false;

    private void OnEnable()
    {
        Init();
    }

    public void Init()
    {
        if (isInitialized) return;
        isInitialized = true;
        
        foreach (var a in _skinStructs)
        {
            if(skinMap.ContainsKey(a.so.Id)) continue;
            skinMap.Add(a.so.Id, a);
        }

        var skinId = DataManager.Instance.PlayerData.GetEquippedSkinId(skinType);
        
        if (skinMap.ContainsKey(skinId))
        {
            ChangeSkin(skinId);
        }
    }

    public void ChangeSkin(string id)
    {
        var skin = skinMap[id];

        if (currentPlayerSkin.so != null)
        {
            if (currentPlayerSkin.so.Id == skin.so.Id) return;
        }

        foreach (var o in _skinStructs)
        {
            if(o.skinOb == null || o.skinOb == skin.skinOb) continue;
            
            if(o.skinOb.activeSelf) o.skinOb.SetActive(false);
        }
        
        if(ren != null && skin.materials != null && skin.materials.Length > 0) ren.sharedMaterials = skin.materials;
        currentPlayerSkin = skin;
        if(currentPlayerSkin.skinOb != null) currentPlayerSkin.skinOb.SetActive(true);
    }
}
