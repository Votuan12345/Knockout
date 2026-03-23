using System;
using System.Collections.Generic;
using UnityEngine;

public class NpcModelSkinManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> models;

    private void OnEnable()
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
    }
}