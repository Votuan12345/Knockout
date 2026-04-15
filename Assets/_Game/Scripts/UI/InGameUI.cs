using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Text;
using Cysharp.Threading.Tasks;
using Game.Input;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InGameUI : PopupUI
{
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private Button jumpButton;
    [SerializeField] private Button attackButton;
    [SerializeField] private Button pickupButton;
    [SerializeField] private TextMeshProUGUI countDownText;
    [SerializeField] private TextMeshProUGUI turnTxt;
    [SerializeField] private List<GameObject> characterPhaseListObjects = new List<GameObject>();
    [SerializeField] private PenguinUI penguinUI;
    //[SerializeField] private Button pauseButton;
    [SerializeField] private TextMeshProUGUI cointTxt;
    
    private WorldCounter worldCounter;
    private bool isCountingDown;

    public PenguinUI PenguinUI => penguinUI;
    
    private void Awake()
    {
        worldCounter = new WorldCounter(countDownText);
        
        penguinUI.Init();
    }

    private void Start()
    {
        jumpButton.onClick.AddListener(inputHandler.OnJumpButtonClick);
        attackButton.onClick.AddListener(inputHandler.OnAttackButtonClick);
        pickupButton.onClick.AddListener(inputHandler.OnCollectCardButtonClick);
        
        //pauseButton.onClick.AddListener(() => GameplayUIManager.Instance.PauseUI.Show());

        GameManager.Instance.OnCoinChanged += SetCoinTxt;
        
        SetCoinTxt(0);
    }

    private void SetCoinTxt(int value)
    {
        using (var sb = MoneyFormatter.Format(DataManager.Instance.PlayerData.Money))
        {
            cointTxt.SetText(sb);
        }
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
        GameLogger.Log("ShowPlanUI: " + isShow);
        if(penguinUI.gameObject.activeSelf != isShow) penguinUI.gameObject.SetActive(isShow);
    }

    public async UniTask StartCountDown(MatchState matchState, float startTime, float endTime, int turn = 0, Action callback = null)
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
                if (turn > 0)
                {
                    if(!turnTxt.gameObject.activeSelf) turnTxt.gameObject.SetActive(true);
                    turnTxt.SetText(ZString.Concat("Round ", turn));
                }
                ShowPlanUI(true);
                break;
            case MatchState.TurnExecute:
                break;
            case MatchState.ShrinkArena:
                break;
            case MatchState.GameOver:
                break;  
        }
        
        if(!countDownText.gameObject.activeSelf) countDownText.gameObject.SetActive(true);
        countDownText.SetText(string.Empty);

        await worldCounter.Start(startTime, endTime, CounterMode.CountDown, prefix, suffix, onCompleted: callback);

        countDownText.gameObject.SetActive(false);
        countDownText.SetText(string.Empty);

        if (matchState == MatchState.TurnPlanning)
        {
            turnTxt.SetText(string.Empty);
            turnTxt.gameObject.SetActive(false);
        }
        
        isCountingDown = false;
    }

    public void ShowPickUpUI(bool isShow)
    {
        pickupButton.gameObject.SetActive(isShow);
    }
    
    public void RestartUI()
    {
        countDownText.gameObject.SetActive(false);
        countDownText.SetText(string.Empty);
        
        turnTxt.SetText(string.Empty);
        turnTxt.gameObject.SetActive(false);
        
        ShowCharacterPhaseUI(true);
        ShowPlanUI(false);
        
        worldCounter.Stop();
        isCountingDown = false;
    }
    
    public void StopCountDown()
    {
        countDownText.gameObject.SetActive(false);
        countDownText.SetText(string.Empty);
        
        turnTxt.SetText(string.Empty);
        turnTxt.gameObject.SetActive(false);
        
        worldCounter.Stop();
        isCountingDown = false;
    }

    private void OnDisable()
    {
        StopCountDown();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        StopCountDown();
        GameManager.Instance.OnCoinChanged -= SetCoinTxt;
    }
}