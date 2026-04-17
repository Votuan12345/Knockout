using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapItemUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image thumbnailImg;
    [SerializeField] private TextMeshProUGUI nameText;
    
    private MapId mapId;

    public event Action<MapId> OnClickEvent;
    
    private void Start()
    {
        button.onClick.AddListener(OnClick);
    }
    
    public void Init(MapId mapId, Sprite thumbnail, string name)
    {
        this.mapId = mapId;
        this.thumbnailImg.sprite = thumbnail;
        this.nameText.SetText(name);
    }

    private void OnClick()
    {
        OnClickEvent?.Invoke(mapId);
    } 
}
