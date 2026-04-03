#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using UnityEngine;

public class Test : MonoBehaviour
{
    [Button("Check Bones")]
    private void CheckBones(SkinnedMeshRenderer smr)
    {
        Debug.Log(smr.bones.Length);
    }
    
    [Button("Set Bones")]
    public void RebindBones(SkinnedMeshRenderer smr, Transform targetRoot)
    {
        var boneMap = new Dictionary<string, Transform>();

        foreach (var t in targetRoot.GetComponentsInChildren<Transform>())
            boneMap[t.name] = t;

        Transform[] newBones = new Transform[smr.bones.Length];

        for (int i = 0; i < smr.bones.Length; i++)
        {
            if (smr.bones[i] == null) continue;
            
            string boneName = smr.bones[i].name;

            if (boneMap.TryGetValue(boneName, out var newBone))
                newBones[i] = newBone;
            else
                Debug.LogError($"Missing bone: {boneName}");
        }

        smr.bones = newBones;

        if (boneMap.TryGetValue(smr.rootBone.name, out var root))
            smr.rootBone = root;
    }
    
    [Button("Chia du")]
    public int ChiaDu(int a, int b)
    {
        return a % b;
    }

    [Button("Copy")]
    private void Copy()
    {
        
    }
}
#endif