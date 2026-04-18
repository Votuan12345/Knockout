using System.Collections;
using System.Collections.Generic;
using Cysharp.Text;
using UnityEngine;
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
    
    //[SerializeField] private PauseUI pauseUI;
    [SerializeField] private RewardPopupController rewardPopupController;
    [SerializeField] private Sprite coinIcon;
    [SerializeField] private int rewardValue = 15;
    [SerializeField] private Button marketingButton;
    [SerializeField] private MarketingSkinPanel marketingPanel;
    [SerializeField] private Button disableUI;
    [SerializeField] private List<GameObject> marketingObjects;
    [SerializeField] private TutorialUI tutorialUI;
    [SerializeField] private RewardPopupController collectedCoinUI;
    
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
    
    private void Start()
    {
        if (marketingButton != null && marketingPanel != null && marketingButton.gameObject.activeSelf)
        {
            marketingButton.onClick.AddListener(marketingPanel.Show);
        }
        
        if (disableUI != null && marketingObjects != null && disableUI.gameObject.activeSelf)
        {
            isDisableUI = true;
            disableUI.onClick.AddListener(OnClickDisableUI);
        }

        if (!rewardPopupController.gameObject.activeSelf)
        {
            rewardPopupController.gameObject.SetActive(true);
        }

        powerUpSelectionUI.Init(GameManager.Instance.GetUnlockedCards());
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