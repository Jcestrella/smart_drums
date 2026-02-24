using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DrumSelectionDialog : MonoBehaviour
{
    [SerializeField] private GameObject container;
    [SerializeField] private Transform contentParent;
    [SerializeField] private Button buttonPrefab;

    private Action<DrumKitDefinition> _onSelected;

    public void Show(
        IReadOnlyList<DrumKitDefinition> kits,
        Action<DrumKitDefinition> onSelected)
    {
        _onSelected = onSelected;

        ClearButtons();

        foreach (var kit in kits)
        {
            var button = Instantiate(buttonPrefab, contentParent);
            var tmp = button.GetComponentInChildren<TextMeshProUGUI>();
            if (tmp)
                tmp.text = kit.displayName;

            button.onClick.AddListener(() =>
            {
                _onSelected?.Invoke(kit);
                Hide();
            });
        }

        container.SetActive(true);
    }

    public void Hide()
    {
        container.SetActive(false);
    }

    private void ClearButtons()
    {
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }
    }
}