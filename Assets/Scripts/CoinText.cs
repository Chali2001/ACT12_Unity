using UnityEngine;
using TMPro;

[RequireComponent(typeof(TextMeshProUGUI))]
public class CoinText : MonoBehaviour
{
    TextMeshProUGUI _text;

    void OnEnable()
    {
        _text = GetComponent<TextMeshProUGUI>();
        CoinManager.OnAddPoints += ChangeText;
        ChangeText();
    }

    void OnDisable()
    {
        CoinManager.OnAddPoints -= ChangeText;
    }

    void ChangeText()
    {
        if (_text != null && CoinManager.Instance != null)
        {
            _text.text = "Monedas: " + CoinManager.Instance.Amount.ToString("0");
        }
    }
}
