using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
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

    private void OnDisable()
    {
        if (modelPreviewParent != null)
            modelPreviewParent.SetActive(false);
    }

#if UNITY_EDITOR
    
    [SerializeField] private List<GameObject> models = new List<GameObject>();
    
    [Button("Create Item Preview By DataBase")]
    private void CreateItemPreview()
    {
        if (type != skinDatabase.GetSkinType())
        {
            Debug.LogError($"{type} is not a SkinType");
            return;
        }

        if (models.Count != skinDatabase.GetAll().Count)
        {
            Debug.LogError($"{type} is not a SkinType");
            return;
        }
        previewModels.Clear();
        
        var list = skinDatabase.GetAll();
        for(int i = previewModels.Count; i < list.Count; i++)
        {
            previewModels.Add(new PreviewModel{dataSO = list[i], model = models[i]});
        }
    }
#endif
}