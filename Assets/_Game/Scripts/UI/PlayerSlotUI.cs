using UnityEngine;
using UnityEngine.UI;

public class PlayerSlotUI : MonoBehaviour
{
    [SerializeField] private Image avatarImage;
    [SerializeField] private GameObject checkmark;   
    [SerializeField] private GameObject emptyState;

    public void SetFound(Sprite avatar = null)
    {
        if (avatar != null) avatarImage.sprite = avatar;
        checkmark.SetActive(true);
        emptyState.SetActive(false);
    }

    public void Reset()
    {
        checkmark.SetActive(false);
        emptyState.SetActive(true);
    }
}