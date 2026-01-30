using System.Collections.Generic;
using UnityEngine;

public class DrumKitView : MonoBehaviour
{
    [SerializeField] private DrumPieceView piecePrefab;

    private readonly Dictionary<string, DrumPieceView> _pieces =
        new Dictionary<string, DrumPieceView>();
    
    private string _selectedPieceId;

    public void Build(DrumKitLayoutSO layout)
    {
        Clear();

        foreach (var p in layout.pieces)
        {
            var piece = Instantiate(piecePrefab, transform);
            var rt = piece.GetComponent<RectTransform>();

            rt.anchoredPosition = p.anchoredPosition;
            rt.sizeDelta = p.size;

            piece.Setup(p.sprite, p.pieceId);
            
            _pieces.Add(p.pieceId, piece);
        }
    }
    
    /// <summary>
    /// Call this when a drum is hit (click or MIDI)
    /// </summary>
    public void HitPiece(string pieceId)
    {
        if (_pieces.TryGetValue(pieceId, out var piece))
        {
            piece.OnHit();
        }
        else
        {
            Debug.LogWarning("No drum piece found for id: " + pieceId);
        }
    }

    private void Clear()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        _pieces.Clear();
    }
    
    public void ResetAll()
    {
        foreach (var piece in _pieces.Values)
        {
            piece.ResetMapping();
        }

        Debug.Log("All drum mappings reset");
    }
}
