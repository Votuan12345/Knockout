using UnityEngine;
using UnityEngine.UI;

public class PlayerSlotUI : MonoBehaviour
{
    [SerializeField] private Image avatarImage;
    [SerializeField] private GameObject checkmark;   

    public void SetFound(Sprite avatar = null)
    {
        if (avatar != null) avatarImage.sprite = avatar;
        checkmark.SetActive(true);
    }

    public void SetAvartar(Sprite avatar)
    {
        if (avatar != null) avatarImage.sprite = avatar;
    }

    public void Reset()
    {
        checkmark.SetActive(false);
    }
}