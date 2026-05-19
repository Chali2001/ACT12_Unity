using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class PowerUp : MonoBehaviour
{
    [SerializeField] float _duration = 8f;
    [SerializeField] float _speedMultiplier = 1.4f;
    [SerializeField] float _jumpMultiplier = 1f;

    CircleCollider2D _collider;
    bool _collected;
    bool _pickupEnabled = true;
    bool _physicsLoot;
    int _groundLayer;

    public void EnablePhysicsLoot()
    {
        _physicsLoot = true;
    }

    void Awake()
    {
        _groundLayer = LayerMask.NameToLayer("Ground");
        _collider = GetComponent<CircleCollider2D>();
        _collider.isTrigger = true;

        Rigidbody2D body = GetComponent<Rigidbody2D>();
        body.bodyType = RigidbodyType2D.Kinematic;
        body.gravityScale = 0f;
        body.simulated = true;
    }

    public void SetPickupEnabled(bool enabled)
    {
        _pickupEnabled = enabled;
    }

    void FixedUpdate()
    {
        if (_collected || !_pickupEnabled)
        {
            return;
        }

        float radius = _collider.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, radius);
        for (int i = 0; i < hits.Length; i++)
        {
            PlayerController player = hits[i].GetComponentInParent<PlayerController>();
            if (player != null)
            {
                Collect(player);
                return;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_physicsLoot || collision.gameObject.layer != _groundLayer)
        {
            return;
        }

        SettleOnGround();
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (_collected || !_pickupEnabled)
        {
            return;
        }

        PlayerController player = collision.GetComponentInParent<PlayerController>();
        if (player == null && collision.CompareTag("Player"))
        {
            player = collision.GetComponent<PlayerController>();
        }

        if (player != null)
        {
            Collect(player);
        }
    }

    public void TryPickup(PlayerController player)
    {
        if (_collected || !_pickupEnabled || player == null)
        {
            return;
        }

        Collect(player);
    }

    void Collect(PlayerController player)
    {
        _collected = true;
        player.ApplyPowerUp(_duration, _speedMultiplier, _jumpMultiplier);
        gameObject.SetActive(false);
    }

    void SettleOnGround()
    {
        Rigidbody2D body = GetComponent<Rigidbody2D>();
        if (body == null || body.bodyType != RigidbodyType2D.Dynamic)
        {
            return;
        }

        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
        body.bodyType = RigidbodyType2D.Kinematic;
    }
}
