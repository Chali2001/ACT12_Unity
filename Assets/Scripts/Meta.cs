using UnityEngine;
using TMPro;

[RequireComponent(typeof(Collider2D))]
public class Meta : MonoBehaviour
{
    void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        TextMeshProUGUI texto = FindFirstObjectByType<TextMeshProUGUI>();
        if (texto != null)
        {
            texto.text = "Nivel completado!";
        }
    }
}
