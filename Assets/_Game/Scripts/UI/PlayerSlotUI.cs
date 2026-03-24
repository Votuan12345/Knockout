using UnityEngine;
using UnityEngine.UI;

public class PlayerSlotUI : MonoBehaviour
{
    [SerializeField] private Image avatarImage;
    [SerializeField] private GameObject checkmark;
    [SerializeField] private GameObject fadeOb;
    
    public void SetFound()
    {
        checkmark.SetActive(true);
        fadeOb.SetActive(false);
    }

    public void SetAvartar(Sprite avatar)
    {
        if (avatar != null) avatarImage.sprite = avatar;
    }

    public void Reset()
    {
        checkmark.SetActive(false);
        fadeOb.SetActive(true);
    }
}