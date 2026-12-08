using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ChoiceButton : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI label;

    private Button button;

    public void Setup(string text, Action onClick)
    {
        if (button == null) button = GetComponent<Button>();

        label.text = text;

        // Evita acumular callbacks de diàlegs anteriors (pool reutilitzat)
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());
    }
}