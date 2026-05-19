using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class Chest : MonoBehaviour
{
    [SerializeField] GameObject _coinPrefab;
    [SerializeField] GameObject _powerUpPrefab;
    [SerializeField] int _coinCount = 12;
    [SerializeField] float _burstMinSpeed = 9f;
    [SerializeField] float _burstMaxSpeed = 15f;
    [SerializeField] float _upwardBoost = 7f;
    [SerializeField] float _pickupDelay = 0.75f;
    [Tooltip("Opcional: sprite del cofre visible (tilemap u otro objeto) para atenuarlo al abrir.")]
    [SerializeField] SpriteRenderer _visual;

    bool _opened;
    static readonly Color OpenedColor = new Color(0.65f, 0.65f, 0.65f, 1f);

    void Awake()
    {
        CircleCollider2D col = GetComponent<CircleCollider2D>();
        col.isTrigger = true;
    }

    void OnDrawGizmos()
    {
        CircleCollider2D col = GetComponent<CircleCollider2D>();
        float radius = col != null ? col.radius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y) : 0.5f;
        Color color = _opened ? new Color(0.5f, 0.5f, 0.5f, 0.5f) : new Color(1f, 0.85f, 0.1f, 0.55f);

        Gizmos.color = color;
        Gizmos.DrawSphere(transform.position, radius);

        Gizmos.color = new Color(1f, 0.5f, 0f, 1f);
        Gizmos.DrawWireSphere(transform.position, radius);

#if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * (radius + 0.2f), gameObject.name);
#endif
    }

    public bool IsOpened()
    {
        return _opened;
    }

    public void Open()
    {
        if (_opened)
        {
            return;
        }

        _opened = true;

        if (_visual != null)
        {
            _visual.color = OpenedColor;
        }

        SpawnLoot();
    }

    void SpawnLoot()
    {
        Vector3 origin = transform.position + new Vector3(0f, 0.4f, 0f);

        if (_coinPrefab != null)
        {
            float angleStep = 360f / _coinCount;
            for (int i = 0; i < _coinCount; i++)
            {
                float angle = (angleStep * i + Random.Range(-8f, 8f)) * Mathf.Deg2Rad;
                Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                direction.y = Mathf.Abs(direction.y) + 0.35f;
                direction.Normalize();

                Vector3 spawnPos = origin + (Vector3)(direction * 0.15f);
                GameObject coin = Instantiate(_coinPrefab, spawnPos, Quaternion.identity);
                SetupLootCoin(coin, direction);
            }
        }

        if (_powerUpPrefab != null)
        {
            float powerUpAngle = Random.Range(70f, 110f) * Mathf.Deg2Rad;
            Vector2 powerUpDir = new Vector2(Mathf.Cos(powerUpAngle), Mathf.Sin(powerUpAngle));
            powerUpDir.Normalize();

            Vector3 powerUpPos = origin + (Vector3)(powerUpDir * 0.2f);
            GameObject powerUp = Instantiate(_powerUpPrefab, powerUpPos, Quaternion.identity);
            SetupLootPowerUp(powerUp, powerUpDir);
        }
    }

    void SetupLootCoin(GameObject coin, Vector2 burstDirection)
    {
        CircleCollider2D pickupCollider = coin.GetComponent<CircleCollider2D>();
        if (pickupCollider != null)
        {
            pickupCollider.isTrigger = true;
        }

        CircleCollider2D groundCollider = coin.AddComponent<CircleCollider2D>();
        groundCollider.isTrigger = false;
        groundCollider.radius = 0.35f;

        Rigidbody2D body = coin.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 2f;
            body.linearDamping = 1.2f;
            body.angularDamping = 2f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            float speed = Random.Range(_burstMinSpeed, _burstMaxSpeed);
            Vector2 velocity = burstDirection * speed + Vector2.up * Random.Range(_upwardBoost * 0.5f, _upwardBoost);
            body.linearVelocity = velocity;
        }

        Coin coinScript = coin.GetComponent<Coin>();
        if (coinScript != null)
        {
            coinScript.EnablePhysicsLoot();
        }

        DelayedPickup delay = coin.AddComponent<DelayedPickup>();
        delay.Configure(_pickupDelay);
    }

    void SetupLootPowerUp(GameObject powerUp, Vector2 burstDirection)
    {
        CircleCollider2D pickupCollider = powerUp.GetComponent<CircleCollider2D>();
        if (pickupCollider != null)
        {
            pickupCollider.isTrigger = true;
        }

        CircleCollider2D groundCollider = powerUp.AddComponent<CircleCollider2D>();
        groundCollider.isTrigger = false;
        groundCollider.radius = 0.45f;

        Rigidbody2D body = powerUp.GetComponent<Rigidbody2D>();
        if (body != null)
        {
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 2f;
            body.linearDamping = 1.2f;
            body.angularDamping = 2f;
            body.constraints = RigidbodyConstraints2D.FreezeRotation;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            float speed = Random.Range(_burstMinSpeed * 0.85f, _burstMaxSpeed * 0.85f);
            Vector2 velocity = burstDirection * speed + Vector2.up * (_upwardBoost * 0.7f);
            body.linearVelocity = velocity;
        }

        PowerUp powerUpScript = powerUp.GetComponent<PowerUp>();
        if (powerUpScript != null)
        {
            powerUpScript.EnablePhysicsLoot();
        }

        DelayedPickup delay = powerUp.AddComponent<DelayedPickup>();
        delay.Configure(_pickupDelay + 0.15f);
    }
}
