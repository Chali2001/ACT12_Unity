using UnityEngine;

[RequireComponent(typeof(FlyEnemyAI))]
[RequireComponent(typeof(CircleCollider2D))]
public class EnemyStomp : MonoBehaviour
{
    [SerializeField] float _stompBounceVelocity = 7f;
    [SerializeField] float _minFallSpeed = 0.35f;

    FlyEnemyAI _enemy;
    CircleCollider2D _bodyCollider;
    CircleCollider2D _stompZone;

    void Awake()
    {
        _enemy = GetComponent<FlyEnemyAI>();
        _bodyCollider = GetComponent<CircleCollider2D>();
        SetupStompZone();
    }

    void SetupStompZone()
    {
        Transform existing = transform.Find("StompZone");
        GameObject zoneObject = existing != null ? existing.gameObject : new GameObject("StompZone");
        zoneObject.transform.SetParent(transform);
        zoneObject.transform.localPosition = new Vector3(0f, 0.18f, 0f);

        _stompZone = zoneObject.GetComponent<CircleCollider2D>();
        if (_stompZone == null)
        {
            _stompZone = zoneObject.AddComponent<CircleCollider2D>();
        }

        _stompZone.isTrigger = true;
        _stompZone.radius = _bodyCollider != null ? _bodyCollider.radius * 0.9f : 0.45f;

        if (_bodyCollider != null)
        {
            zoneObject.transform.localPosition = new Vector3(0f, _bodyCollider.offset.y + _bodyCollider.radius * 0.6f, 0f);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryStomp(collision.collider);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        TryStomp(collision.collider);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryStomp(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryStomp(other);
    }

    void TryStomp(Collider2D other)
    {
        if (_enemy == null || _enemy.IsDead || other == null)
        {
            return;
        }

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null)
        {
            return;
        }

        Rigidbody2D playerBody = player.GetComponent<Rigidbody2D>();
        if (playerBody == null)
        {
            return;
        }

        if (playerBody.linearVelocity.y > -_minFallSpeed)
        {
            return;
        }

        if (!IsStompFromAbove(player.transform.position))
        {
            return;
        }

        _enemy.DieFromStomp();
        playerBody.linearVelocity = new Vector2(playerBody.linearVelocityX, _stompBounceVelocity);
    }

    bool IsStompFromAbove(Vector3 playerPosition)
    {
        if (_bodyCollider == null)
        {
            return false;
        }

        Bounds bounds = _bodyCollider.bounds;
        return playerPosition.y >= bounds.min.y + bounds.size.y * 0.35f;
    }
}
