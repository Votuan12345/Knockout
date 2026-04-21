using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapSelectUI : PopupUI
{
    [SerializeField] private MapInfoDatabaseSO mapInfoDatabase;
    [SerializeField] private MapItemUI mapItemUIPrefab;
    [SerializeField] private RectTransform content;
    [SerializeField] private Button exitBtn;
    
    private HomeNavigator homeNavigator;

    private void Start()
    {
        exitBtn.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
            homeNavigator.GoToMenu();
        });
    }

    public void Init(HomeNavigator homeNavigator)
    {
        this.homeNavigator = homeNavigator;
        
        foreach (var item in mapInfoDatabase.GetAll())
        {
            var mapItem = Instantiate(mapItemUIPrefab, content);
            mapItem.Init(item.Id, item.Thumbnail, item.Name);
            mapItem.OnClickEvent += HandleSelectMap;
        }
    }

    private void HandleSelectMap(MapId mapId)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
        GameManager.Instance.SetMapId(mapId);
        homeNavigator.GoToMatchmaking();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        foreach (var item in mapInfoDatabase.GetAll())
        {
            var mapItem = Instantiate(mapItemUIPrefab, content);
            mapItem.OnClickEvent -= HandleSelectMap;
        }
    }

    public override void Show(Action callback = null)
    {
        panel?.SetActive(true);
    }

    public override void Hide(Action callback = null)
    {
        panel?.SetActive(false);
    }
}