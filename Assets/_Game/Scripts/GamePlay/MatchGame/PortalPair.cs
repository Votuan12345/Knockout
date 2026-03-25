using System;
using UnityEngine;

[Serializable]
public class PortalPair
{
    public Portal PortalA;
    public Portal PortalB;
    public int    GroupId; 
    
    public void Init()
    {
        PortalA.Init(PortalB, GroupId);
        PortalB.Init(PortalA, GroupId);
    }

    public void Restart()
    {
        PortalA.Restart();
        PortalB.Restart();
    }
}