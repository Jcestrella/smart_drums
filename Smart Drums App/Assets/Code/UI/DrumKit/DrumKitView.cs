using System.Collections.Generic;
using UnityEngine;

public class DrumKitView : MonoBehaviour
{
    [SerializeField] private DrumPieceView piecePrefab;

    private Dictionary<string, DrumPieceView> pieces =
        new Dictionary<string, DrumPieceView>();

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
            pieces.Add(p.pieceId, piece);
        }
    }

    private void Clear()
    {
        foreach (Transform child in transform)
            Destroy(child.gameObject);

        pieces.Clear();
    }
}
