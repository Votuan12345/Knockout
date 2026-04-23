using System.Collections;
using System.Collections.Generic;
using Cysharp.Text;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class GameplayUIManager : Singleton<GameplayUIManager>
{
    [SerializeField] private InGameUI inGameUI;
    [SerializeField] private FadeUI fadeUI;
    [SerializeField] private ReviveUI reviveUI;
    [SerializeField] private LoseUI loseUI;
    [SerializeField] private WinUI winUI;
    [SerializeField] private PowerUpSelectionUI powerUpSelectionUI;
    [SerializeField] private NotificationController notificationController;
    [SerializeField] private PowerUpReviewUI  powerUpReviewUI;
    [SerializeField] private PowerUpGiftPopup  powerUpGiftPopup;
    
    //[SerializeField] private PauseUI pauseUI;
    [SerializeField] private RewardPopupController rewardPopupController;
    [SerializeField] private Sprite coinIcon;
    [SerializeField] private int rewardValue = 15;
    [SerializeField] private Button marketingButton;
    [SerializeField] private MarketingSkinPanel marketingPanel;
    [FormerlySerializedAs("disableUI")] [SerializeField] private Button disableButton;
    [SerializeField] private List<GameObject> marketingObjects;
    [SerializeField] private TutorialUI tutorialUI;
    [SerializeField] private RewardPopupController collectedCoinUI;
    [SerializeField] private Button hackIceButton;
    [SerializeField] private HackCoin hackIcePanel;
    
    private bool isDisableUI;
    
    //public PauseUI PauseUI => pauseUI;
    public ReviveUI ReviveUI => reviveUI;
    public InGameUI InGameUI => inGameUI;
    public FadeUI FadeUI => fadeUI;
    public WinUI WinUI => winUI;
    public LoseUI LoseUI => loseUI;
    public RewardPopupController RewardPopupController => rewardPopupController;
    public TutorialUI TutorialUI => tutorialUI;
    public PowerUpSelectionUI PowerUpSelectionUI => powerUpSelectionUI;
    public PowerUpReviewUI PowerUpReviewUI => powerUpReviewUI;
    public PowerUpGiftPopup  PowerUpGiftPopup => powerUpGiftPopup;
    
    private void Start()
    {
        if (marketingButton != null)
        {
            if (marketingPanel != null && ManagerAds.ins != null && ManagerAds.ins.isMaketing)
            {
                marketingButton.onClick.AddListener(marketingPanel.Show);
                marketingButton.gameObject.SetActive(true);
            }
            else marketingButton.gameObject.SetActive(false);
        }

        if (disableButton != null)
        {
            if (marketingObjects != null && ManagerAds.ins != null && ManagerAds.ins.isMaketing)
            {
                disableButton.gameObject.SetActive(true);
                isDisableUI = true;
                disableButton.onClick.AddListener(OnClickDisableUI);
            }
            else disableButton.gameObject.SetActive(false);
        }

        if (hackIceButton != null)
        {
            if (hackIcePanel != null && ManagerAds.ins != null && ManagerAds.ins.isMaketing)
            {
                hackIceButton.onClick.AddListener(() => hackIcePanel.Show());
                hackIceButton.gameObject.SetActive(true);
            }
            else hackIceButton.gameObject.SetActive(false);
        }
        
        if (!rewardPopupController.gameObject.activeSelf)
        {
            rewardPopupController.gameObject.SetActive(true);
        }

        powerUpSelectionUI.Init(GameManager.Instance.BoosterDatabase, GameplayManager.Instance.BoosterExecutor);
        powerUpGiftPopup.Init();
    }

    public void RestartGameUI()
    {
        inGameUI.RestartUI();
        fadeUI.FadeIn(duration: 0.4f, onComplete: () =>
        {
            GameplayManager.Instance.SetUpRestartGame();
            fadeUI.FadeOut(duration: 0.4f, delay: 0.15f, onComplete: () => GameplayManager.Instance.RestartGame());
        });
    }

    public void OnReviveDecisionUI(bool acceptRevive)
    {
        GameplayManager.Instance.OnReviveDecision(acceptRevive);
    }

    public void ShowRewardPopup()
    {
        GameManager.Instance.RewardHitPenguin(rewardValue);
        rewardPopupController.Show(ZString.Concat("Knockout! +", rewardValue), coinIcon);
    }

    public void ShowCollectedCoin(int amount)
    {
        GameManager.Instance.ClaimCoin(amount);
        collectedCoinUI.Show(ZString.Concat("+", amount), coinIcon);
    }

    private void OnClickDisableUI()
    {
        foreach (var obj in marketingObjects)
        {
            obj.SetActive(!isDisableUI);
        }
                
        isDisableUI = !isDisableUI;
    }
    
    public void ShowNotification(string message, NotificationType type = NotificationType.Normal)
        => notificationController.Show(message, type);
}