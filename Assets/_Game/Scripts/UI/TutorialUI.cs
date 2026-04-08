
using UnityEngine;

public class TutorialUI : MonoBehaviour
{
    [SerializeField] private GameObject swipeTutorialObject;
    [SerializeField] private GameObject addPowerTutorialObject;
    [SerializeField] private GameObject removePowerTutorialObject;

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

    public void HideAll()
    {
        ShowSwipe(false);
        ShowAddPower(false);
        ShowRemovePower(false);
    }
}