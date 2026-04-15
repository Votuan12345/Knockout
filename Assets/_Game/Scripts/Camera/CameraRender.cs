using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class CameraRender : MonoBehaviour
{
    [SerializeField] private Transform _cameraCharacterPos;
    [SerializeField] private Transform _cameraGachaPos;
    [SerializeField] private RenderTexture characterPreview;
    [SerializeField] private RenderTexture gachaPreview;
    [FormerlySerializedAs("camera")] [SerializeField] private Camera _camera;
    
    private void Start()
    {
        _camera.gameObject.SetActive(false);
    }

    public void ChangeCharacterPreview()
    {
        _camera.gameObject.SetActive(true);
        _camera.targetTexture = characterPreview;
        _camera.transform.position = _cameraCharacterPos.position;
    }

    public void ChangeGachaPreview()
    {
        _camera.gameObject.SetActive(true);
        _camera.targetTexture = gachaPreview;
        _camera.transform.position = _cameraGachaPos.position;
    }

    public void Hide()
    {
        _camera.gameObject.SetActive(false);
        _camera.targetTexture = null;
    }
}
