using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRender : MonoBehaviour
{
    [SerializeField] private Transform _cameraCharacterPos;
    [SerializeField] private Transform _cameraGachaPos;
    [SerializeField] private RenderTexture characterPreview;
    [SerializeField] private RenderTexture gachaPreview;
    [SerializeField] private Camera camera;
    
    private void Start()
    {
        camera.gameObject.SetActive(false);
    }

    public void ChangeCharacterPreview()
    {
        camera.gameObject.SetActive(true);
        camera.targetTexture = characterPreview;
        camera.transform.position = _cameraCharacterPos.position;
    }

    public void ChangeGachaPreview()
    {
        camera.gameObject.SetActive(true);
        camera.targetTexture = gachaPreview;
        camera.transform.position = _cameraGachaPos.position;
    }

    public void Hide()
    {
        camera.gameObject.SetActive(false);
        camera.targetTexture = null;
    }
}
