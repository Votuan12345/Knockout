using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VibrationManager : MonoBehaviour
{
    public void VibateChanged(bool isVibate)
    {
        DataManager.Instance.PlayerData.IsVibrateOn = isVibate;
    }

    public void PlayVibration()
    {
        var isVibate = DataManager.Instance.PlayerData.IsVibrateOn;

        if (isVibate)
        {
            Vibration.VibrateNope();
        }
    }
}