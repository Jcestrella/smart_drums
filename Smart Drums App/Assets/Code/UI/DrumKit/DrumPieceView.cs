using UnityEngine;
using UnityEngine.UI;

public class DrumPieceView : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image highlight;

    public string pieceId;

    public void Setup(Sprite sprite, string id)
    {
        pieceId = id;
        icon.sprite = sprite;
        SetMapped(false);
    }

    public void SetMapped(bool mapped)
    {
        highlight.gameObject.SetActive(mapped);
    }

    public void OnClick()
    {
        Debug.Log("Clicked piece: " + pieceId);
    }
}
