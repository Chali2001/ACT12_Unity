using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    Vector2 _direction;
    float _speed;
    float _lifeTimer;

    public void Init(Vector2 direction, float speed, float lifetime)
    {
        _direction = direction;
        _speed = speed;
        _lifeTimer = lifetime;
    }

    void Update()
    {
        transform.position += (Vector3)(_direction * _speed * Time.deltaTime);

        _lifeTimer -= Time.deltaTime;
        if (_lifeTimer <= 0f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponentInParent<PlayerController>() != null)
        {
            Destroy(gameObject);
        }
    }
}
