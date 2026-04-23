using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GiftCardSlot : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameTxt;

    public void Setup(BoosterCardSO card)
    {
        icon.sprite = card.icon;
        nameTxt.SetText(card.cardName);

        gameObject.SetActive(true);
        transform.localScale = Vector3.zero;
    }

    public void PlayEnterAnimation()
    {
        transform.DOScale(1f, 0.3f)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }
}