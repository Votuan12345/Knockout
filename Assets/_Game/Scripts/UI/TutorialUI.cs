using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private GameObject swipeTutorialObject;
    [SerializeField] private GameObject addPowerTutorialObject;
    [SerializeField] private GameObject removePowerTutorialObject;
    [SerializeField] private GameObject clickBoosterTutorialObject;
    [SerializeField] private BlinkEffect blinkEffect;
    [SerializeField] private GameObject textObject;
    
    public void ShowSwipe(bool show)
    {
        if (swipeTutorialObject != null)
            swipeTutorialObject.SetActive(show);
    }

    public void ShowAddPower(bool show)
    {
        if (addPowerTutorialObject != null)
            addPowerTutorialObject.SetActive(show);
    }

    public void ShowRemovePower(bool show)
    {
        if (removePowerTutorialObject != null)
            removePowerTutorialObject.SetActive(show);
    }

    public void ShowBlinkEffect(bool show)
    {
        Debug.Log("Blink " + show);
        if (blinkEffect != null)
        {
            if (show)
                blinkEffect.StartBlinking();
            else
                blinkEffect.StopBlinking();
        }
    }

    public void ShowTextObject(bool show)
    {
        if (textObject != null)
            textObject.SetActive(show);
    }

    public void ShowBoosterObject(bool show)
    {
        if (clickBoosterTutorialObject != null)
        {
            clickBoosterTutorialObject.SetActive(show);
        }
    }

    public void HideAll()
    {
        ShowSwipe(false);
        ShowAddPower(false);
        ShowRemovePower(false);
        ShowBlinkEffect(false);
        ShowTextObject(false);
        ShowBoosterObject(false);
    }
}