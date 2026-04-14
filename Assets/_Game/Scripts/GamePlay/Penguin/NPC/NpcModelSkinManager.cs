using System;
using System.Collections.Generic;
using EPOOutline;
using Game.Penguin;
using UnityEngine;

public class NpcModelSkinManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> models;

    private PenguinNpcController npc;
    private Outlinable outlinable;

    public void Init(PenguinNpcController npc, Outlinable outlinable)
    {
        this.npc = npc;
        this.outlinable = outlinable;
        
        RandomSkin();
    }
    
    private void RandomSkin()
    {
        int index = UnityEngine.Random.Range(0, models.Count);

        for (int i = 0; i < models.Count; i++)
        {
            if (index == i) 
            {
                models[i].SetActive(true);
            }
            else
            {
                models[i].SetActive(false);
            }
        }
        
        var render =  models[index].GetComponent<SkinnedMeshRenderer>();
        if (render != null) outlinable.AddRenderer(render);
    }
}