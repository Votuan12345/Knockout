using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapItemUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image thumbnailImg;
    
    private MapId mapId;
    public event Action<MapId> OnClickEvent;
    
    private void Start()
    {
        button.onClick.AddListener(OnClick);
    }

    public void Init(MapId mapId, Sprite thumbnail)
    {
        this.mapId = mapId;
        thumbnailImg.sprite = thumbnail;
    }

    private void OnClick()
    {
        OnClickEvent.Invoke(mapId);
    }
}
