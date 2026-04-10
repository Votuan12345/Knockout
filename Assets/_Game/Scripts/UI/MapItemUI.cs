using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapItemUI : MonoBehaviour
{
    [SerializeField] private Image thumbnailImg;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private GameObject mask;
    
    private MapId mapId;

    public void Init(MapId mapId, Sprite thumbnail, string name)
    {
        this.mapId = mapId;
        this.thumbnailImg.sprite = thumbnail;
        this.nameText.SetText(name);
    }
    
    public void SetSelected(bool selected)
    {
        mask.SetActive(!selected);
    }
}
