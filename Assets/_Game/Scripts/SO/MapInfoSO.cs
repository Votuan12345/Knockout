using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Map/MapInfo")]
public class MapInfoSO : ScriptableObject
{
    public MapId Id;
    public Sprite Thumbnail;
    [TextArea] public string Description;
}