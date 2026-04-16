using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class PlayerSkinManager : MonoBehaviour
{
    [SerializeField] private List<SkinStruct> _skinStructs = new List<SkinStruct>();
    [SerializeField] private Renderer ren;
    [SerializeField] private SkinType skinType;

    private readonly Dictionary<string, SkinStruct> skinMap = new Dictionary<string, SkinStruct>();
    private SkinStruct currentPlayerSkin;
    private bool isInitialized = false;
    private List<Renderer> renderers = new List<Renderer>();
    
    public SkinStruct CurrentPlayerSkin => currentPlayerSkin;
    public IReadOnlyList<Renderer> Renderers => renderers;
    
    public void Init()
    {
        if (isInitialized) return;
        isInitialized = true;
        
        renderers.Clear();
        if(ren != null) renderers.Add(ren);
        
        foreach (var a in _skinStructs)
        {
            if (skinMap.ContainsKey(a.so.Id)) continue;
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
            if (o.skinOb == null || o.skinOb == skin.skinOb) continue;

            if (o.skinOb.activeSelf) o.skinOb.SetActive(false);
        }

        if (ren != null && skin.materials != null && skin.materials.Length > 0) ren.sharedMaterials = skin.materials;
        currentPlayerSkin = skin;
        if (currentPlayerSkin.skinOb != null)
        {
            currentPlayerSkin.skinOb.SetActive(true);
            var render = currentPlayerSkin.skinOb.GetComponent<Renderer>();
            
            if(render != null) renderers.Add(render);
        }
    }

#if UNITY_EDITOR
    [SerializeField] private List<GameObject> skinsModel = new List<GameObject>();
    [SerializeField] private SkinDatabaseSOBase skinDatabase;
    
    [Button("Set Skin")]
    private void Setup()
    {
        if (skinType != skinDatabase.GetSkinType())
        {
            Debug.LogError("Type " + skinType + " not supported");
            return;
        }

        if (skinsModel.Count != skinDatabase.GetAll().Count)
        {
            Debug.LogError("Incorrect number of skins");
            return;
        }
        
        _skinStructs.Clear();

        int i = 0;
        foreach (var a in skinDatabase.GetAll())
        {
            _skinStructs.Add(new SkinStruct{skinOb = skinsModel[i], materials = null, so = a});
            i++;
        }
    }
#endif
}