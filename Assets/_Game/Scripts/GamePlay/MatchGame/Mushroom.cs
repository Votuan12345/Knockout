using Game.Penguin;
using UnityEngine;

public class Mushroom : Jelly
{
    private PenguinController _owner;

    protected override void Start()
    {
        isAnimate = false;
    }

    public void Init(PenguinController owner)
    {
        _owner = owner;
    }

    protected override void HandleCollision(PenguinController penguin)
    {
        base.HandleCollision(penguin);
        
        if (penguin != null && penguin != _owner)
        {
            penguin.RegisterHit(_owner);
        }
    }
}