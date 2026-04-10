using UnityEngine;

[CreateAssetMenu(menuName = "Game/Loading/MapLoadingSO")]
public class MapLoadingSO : ScriptableObject
{
    public MapId MapId;
    public string DisplayName = "Find Player...";
    public Sprite LoadingBackground;
}