using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public struct PreviewModel
{
    public SkinDataSO dataSO;
    public GameObject model;
}

public class SkinTap : MonoBehaviour
{
    [SerializeField] private SkinDatabaseSOBase skinDatabase;
    [SerializeField] private Button tapButton;
    [SerializeField] private SkinType type;
    [SerializeField] private Image img;
    [SerializeField] private Sprite iconOn;
    [SerializeField] private Sprite iconOff;
    [SerializeField] private List<PreviewModel> previewModels = new();
    [SerializeField] private GameObject modelPreviewParent;

    private readonly Dictionary<string, GameObject> _modelMap = new();

    public SkinDatabaseSOBase SkinDatabase => skinDatabase;
    public SkinType Type => type;

    public event Action<SkinTap> OnTapClicked;

    public void Init()
    {
        foreach (var preview in previewModels)
        {
            if (preview.dataSO == null || _modelMap.ContainsKey(preview.dataSO.Id)) continue;
            _modelMap[preview.dataSO.Id] = preview.model;
        }

        img.sprite = iconOff;
    }

    private void Start()
    {
        tapButton.onClick.AddListener(() => OnTapClicked?.Invoke(this));
    }

    public GameObject GetModelById(string id)
    {
        _modelMap.TryGetValue(id, out var model);
        return model;
    }

    public void SetTabVisible(bool visible)
    {
        if (modelPreviewParent != null)
            modelPreviewParent.SetActive(visible);
        
        img.sprite = visible ? iconOn : iconOff;
    }

    public void ShowPreview(string equippedId, ref GameObject currentPreview)
    {
        var newPreview = GetModelById(equippedId);
        
        if (currentPreview != null && currentPreview != newPreview)
            currentPreview.SetActive(false);

        if (newPreview != null)
            newPreview.SetActive(true);

        currentPreview = newPreview;
    }
}