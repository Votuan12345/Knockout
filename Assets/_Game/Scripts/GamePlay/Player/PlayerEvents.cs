using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEvents : MonoBehaviour
{
    public virtual void OnMoveSfx()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxMove, 0.9f);
    }
}
