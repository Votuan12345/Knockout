using System.Collections;
using System.Collections.Generic;
using Coffee.UIEffects;
using UnityEngine;

public class TestUIEffect : UIEffect
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void SetRate(float rate, UIEffectTweener.CullingMask cullingMask)
    {
        throw new System.NotImplementedException();
    }

    public override bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
    {
        throw new System.NotImplementedException();
    }
}
