using System;
using System.Collections;
using System.Collections.Generic;
using Game.Input;
using UnityEngine;
using UnityEngine.UI;

public class InGameUI : PopupUI
{
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private Button jumpButton;

    private void Start()
    {
        jumpButton.onClick.AddListener(inputHandler.OnJumpButtonClick);
    }
}
