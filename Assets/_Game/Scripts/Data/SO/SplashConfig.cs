// SplashConfig.cs
using UnityEngine;

[System.Serializable]
public class SplashConfig
{
    public string LoadingName;
    public Sprite Background;

    public static SplashConfig Home(Sprite bg) => new()
    {
        LoadingName = "Loading...",
        Background  = bg
    };

    public static SplashConfig Map(Sprite bg, string mapName) => new()
    {
        LoadingName = mapName,
        Background  = bg
    };
}