using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        TryPickup(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryPickup(other);
    }

    void TryPickup(Collider2D other)
    {
        PowerUp powerUp = other.GetComponent<PowerUp>();
        if (powerUp == null)
        {
            return;
        }

        PlayerController player = GetComponentInParent<PlayerController>();
        if (player != null)
        {
            powerUp.TryPickup(player);
        }
    }
}
