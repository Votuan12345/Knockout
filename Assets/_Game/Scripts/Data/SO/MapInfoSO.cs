using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Map/MapInfo")]
public class MapInfoSO : ScriptableObject
{
    public MapId Id;
    public Sprite Thumbnail;
    public string Name;
    [TextArea] public string Description;
}