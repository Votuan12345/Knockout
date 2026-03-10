using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Input;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InGameUI : PopupUI
{
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private Button jumpButton;
    [SerializeField] private TextMeshProUGUI countDownText;
    [SerializeField] private List<GameObject> characterPhaseListObjects = new List<GameObject>();
    [SerializeField] private PenguinUI penguinUI;
    
    private WorldCounter worldCounter;
    private bool isCountingDown;

    private void Awake()
    {
        worldCounter = new WorldCounter(countDownText);
    }

    private void Start()
    {
        jumpButton.onClick.AddListener(inputHandler.OnJumpButtonClick);
    }

    public void ShowCharacterPhaseUI(bool isShow)
    {
        foreach (GameObject obj in characterPhaseListObjects)
        {
            if (obj != null)
            {
                if (obj.activeSelf != isShow) obj.SetActive(isShow);
            }
        }
    }

    public void ShowPlanUI(bool isShow)
    {
        if(penguinUI.gameObject.activeSelf != isShow) penguinUI.gameObject.SetActive(isShow);
    }

    public async UniTask StartCountDown(MatchState matchState, float startTime, float endTime, Action callback = null)
    {
        if (isCountingDown) return;
        isCountingDown = true;

        string prefix = string.Empty;
        string suffix = string.Empty;

        switch (matchState)
        {
            case MatchState.CharacterCountdown:
                prefix = "Game starts in ";
                suffix = " s";
                ShowCharacterPhaseUI(true);
                break;
            case MatchState.TurnPlanning:
                prefix = "Aim revealing in ";
                ShowPlanUI(true);
                break;
            case MatchState.TurnExecute:
                break;
            case MatchState.ShrinkArena:
                break;
            case MatchState.GameOver:
                break;  
        }
        countDownText.gameObject.SetActive(true);
        countDownText.SetText(string.Empty);

        await worldCounter.Start(startTime, endTime, CounterMode.CountDown, prefix, suffix, onCompleted: callback);

        countDownText.gameObject.SetActive(false);
        countDownText.SetText(string.Empty);
        isCountingDown = false;
    }

    public void StopCountDown()
    {
        worldCounter.Stop();
        isCountingDown = false;
    }

    private void OnDisable()
    {
        StopCountDown();
    }

    private void OnDestroy()
    {
        StopCountDown();
    }
}