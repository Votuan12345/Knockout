using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Cysharp.Text;
using Cysharp.Threading.Tasks;

public class RewardUI : MonoBehaviour
{
    [SerializeField] private RewardCollector cointCollector;
    [SerializeField] private RewardCollector cupCollector;
    [SerializeField] private TextMeshProUGUI moneyCollectedTxt;
    [SerializeField] private RewardValue rewardPrefab;
    [SerializeField] private RewardValue cupPrefab;
    [SerializeField] private RectTransform cupPos;
    [SerializeField] private RectTransform moneyPos;

    private int currentMoney = 0;
    private RewardEffectQueue rewardQueue;

    private void Awake()
    {
        rewardQueue = new RewardEffectQueue();
    }

    private void Start()
    {
        currentMoney = DataManager.Instance.PlayerData.Money;

        cointCollector.OnRewardCollected += SetMoneyCollectedTxt;
        cointCollector.OnRewardCollected += SFXCollected;
        
        cointCollector.IgnoreTimeScale = true;
        //cupCollector.OnRewardCollected += SFXCollected;
        SetMoneyCollectedTxt(0);
    }

    public void StartRewardEffect(int amount)
    {
        if (amount <= 0)
        {
            SetMoneyCollectedTxt(amount);
            return;
        }

        rewardQueue
            .Enqueue(() =>
                cointCollector.CollectRewards(
                    moneyPos,
                    amount,
                    rewardPrefab
                )
            )
            .Forget();
    }

    public void StartCupEffect(int cup)
    {
        if (cup <= 0) return;

        rewardQueue
            .Enqueue(() =>
                cupCollector.CollectRewards(
                    cupPos,
                    cup,
                    cupPrefab
                )
            )
            .Forget();
    }

    private void SetMoneyCollectedTxt(int money)
    {
        currentMoney += money;

        using (var sb = MoneyFormatter.Format(currentMoney))
        {
            moneyCollectedTxt.SetText(sb);
        }
    } 

    private void SFXCollected(int count)
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxEffectCollected);
    }
}
