using System;
using System.Collections.Generic;
using UnityEngine;

public class NpcArrowSkinManager : MonoBehaviour
{
    [SerializeField] private Renderer ren;
    [SerializeField] private List<Material> arrowSkinMaterials;

    private void OnEnable()
    {
        RandomArrowSkin();
    }

    private void RandomArrowSkin()
    {
        int index = UnityEngine.Random.Range(0, arrowSkinMaterials.Count);
        ren.sharedMaterial = arrowSkinMaterials[index];
    }
}