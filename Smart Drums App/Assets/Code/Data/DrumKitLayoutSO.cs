using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DrumKitLayoutSO", menuName = "SmartDrums/Drum Kit Layout")]
public class DrumKitLayoutSO : ScriptableObject
{
    public List<DrumPieceLayout> pieces;
}

[System.Serializable]
public class DrumPieceLayout
{
    public string pieceId;
    public Sprite sprite;
    public Vector2 anchoredPosition;
    public Vector2 size;
}
