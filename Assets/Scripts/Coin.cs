using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class Coin : MonoBehaviour
{
    [SerializeField] float _coinValue = 1;

    bool _physicsLoot;
    int _groundLayer;

    public void EnablePhysicsLoot()
    {
        _physicsLoot = true;
    }

    void Awake()
    {
        _groundLayer = LayerMask.NameToLayer("Ground");

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null)
        {
            return;
        }

        if (sr.sprite == null)
        {
            Sprite[] sprites = Resources.LoadAll<Sprite>("Moneda");
            if (sprites.Length > 0)
            {
                sr.sprite = sprites[0];
            }
        }

        sr.color = Color.white;
        sr.sortingOrder = 20;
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
        if (CoinManager.Instance == null)
        {
            return;
        }

        if (!collision.CompareTag("Player") && collision.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        CoinManager.Instance.AddCoin(_coinValue);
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
