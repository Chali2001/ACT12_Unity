using UnityEngine;

[RequireComponent(typeof(FlyEnemyAI))]
public class EnemyShooter : MonoBehaviour
{
    [SerializeField] float projectileSpeed = 8f;
    [SerializeField] float projectileLifetime = 3f;

    FlyEnemyAI _flyEnemy;

    void Awake()
    {
        _flyEnemy = GetComponent<FlyEnemyAI>();
    }

    void OnEnable()
    {
        _flyEnemy.Fire += Shoot;
    }

    void OnDisable()
    {
        _flyEnemy.Fire -= Shoot;
    }

    void Shoot()
    {
        if (_flyEnemy.Player == null)
        {
            return;
        }

        Vector2 direction = _flyEnemy.Player.position - transform.position;
        if (direction.sqrMagnitude < 0.01f)
        {
            return;
        }

        direction.Normalize();

        Vector3 spawnPos = transform.position + (Vector3)(direction * 0.6f);
        spawnPos.y += 0.2f;

        GameObject projectile = new GameObject("EnemyProjectile");
        projectile.transform.position = spawnPos;
        projectile.transform.localScale = Vector3.one * 0.35f;

        SpriteRenderer sr = projectile.AddComponent<SpriteRenderer>();
        sr.sprite = CreateProjectileSprite();
        sr.color = new Color(1f, 0.55f, 0.1f, 1f);
        sr.sortingOrder = 14;

        CircleCollider2D col = projectile.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        Rigidbody2D rb = projectile.AddComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        EnemyProjectile projectileLogic = projectile.AddComponent<EnemyProjectile>();
        projectileLogic.Init(direction, projectileSpeed, projectileLifetime);
    }

    static Sprite _cachedSprite;

    static Sprite CreateProjectileSprite()
    {
        if (_cachedSprite != null)
        {
            return _cachedSprite;
        }

        const int size = 32;
        Texture2D texture = new Texture2D(size, size);
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        float radius = size * 0.45f;
        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                float alpha = Mathf.Clamp01(1f - (d / radius));
                alpha = Mathf.SmoothStep(0f, 1f, alpha);
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();
        _cachedSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
        return _cachedSprite;
    }
}
