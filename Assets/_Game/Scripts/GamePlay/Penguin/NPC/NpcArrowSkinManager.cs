using System;
using System.Collections.Generic;
using EPOOutline;
using Game.Penguin;
using UnityEngine;

public class NpcArrowSkinManager : MonoBehaviour
{
    [SerializeField] private Renderer ren;
    [SerializeField] private List<Material> arrowSkinMaterials;
    
    private Outlinable  outlinable;
    private PenguinNpcController npc;

    public void Init(PenguinNpcController npc, Outlinable outlinable)
    {
        this.npc = npc;
        this.outlinable = outlinable;
        
        RandomArrowSkin();
    }

    private void RandomArrowSkin()
    {
        int index = UnityEngine.Random.Range(0, arrowSkinMaterials.Count);
        ren.sharedMaterial = arrowSkinMaterials[index];
        
        outlinable.AddRenderer(ren);
    }
}