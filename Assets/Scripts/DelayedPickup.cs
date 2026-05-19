using System.Collections;
using UnityEngine;

public class DelayedPickup : MonoBehaviour
{
    [SerializeField] float _delay = 0.75f;

    Collider2D[] _colliders;
    PowerUp _powerUp;

    public void Configure(float delay)
    {
        _delay = delay;
    }

    void Awake()
    {
        _colliders = GetComponents<Collider2D>();
        _powerUp = GetComponent<PowerUp>();
        SetPickupActive(false);
    }

    void Start()
    {
        StartCoroutine(EnablePickupAfterDelay());
    }

    IEnumerator EnablePickupAfterDelay()
    {
        yield return new WaitForSeconds(_delay);
        SetPickupActive(true);
        Destroy(this);
    }

    void SetPickupActive(bool active)
    {
        for (int i = 0; i < _colliders.Length; i++)
        {
            _colliders[i].enabled = active;
        }

        if (_powerUp != null)
        {
            _powerUp.SetPickupEnabled(active);
        }
    }
}
