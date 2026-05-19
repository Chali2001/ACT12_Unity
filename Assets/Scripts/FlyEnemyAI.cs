using System;
using UnityEngine;

public class FlyEnemyAI : MonoBehaviour
{
    enum EFly
    {
        Move,
        Attack
    }

    public Transform Player;
    public float speed = 3f;
    [SerializeField] Vector2 direction = new Vector2(1f, 0f);
    [SerializeField] bool groundPatrol = true;
    [SerializeField] LayerMask Ground;
    public Transform UpPoint;
    public Transform LateralPoint;
    public Transform DownPoint;
    [SerializeField] float attackDistance = 10f;
    [SerializeField] float radiusDetectWalls = 0.25f;

    public Action Fire;

    Rigidbody2D _rigidbody;
    FSM<EFly> brain;
    bool upHit;
    bool lateralHit;
    bool downHit;
    float timerToShoot;
    bool _isDead;

    public bool IsDead => _isDead;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        InitSFM();

        if (groundPatrol && _rigidbody != null)
        {
            _rigidbody.gravityScale = Mathf.Max(_rigidbody.gravityScale, 1f);
            direction.y = 0f;
        }
    }

    void Update()
    {
        if (_isDead)
        {
            return;
        }

        brain.Update();
    }

    public void DieFromStomp()
    {
        if (_isDead)
        {
            return;
        }

        _isDead = true;
        Fire = null;

        if (_rigidbody != null)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.bodyType = RigidbodyType2D.Kinematic;
        }

        Collider2D bodyCollider = GetComponent<Collider2D>();
        if (bodyCollider != null)
        {
            bodyCollider.enabled = false;
        }

        EnemyShooter shooter = GetComponent<EnemyShooter>();
        if (shooter != null)
        {
            shooter.enabled = false;
        }

        enabled = false;

        SpriteRenderer visual = GetComponentInChildren<SpriteRenderer>();
        if (visual != null)
        {
            visual.color = new Color(1f, 1f, 1f, 0.35f);
        }

        Destroy(gameObject, 0.35f);
    }

    void InitSFM()
    {
        brain = new FSM<EFly>(EFly.Move);
        brain.SetOnEnter(EFly.Attack, () => timerToShoot = 0f);
        brain.SetOnStay(EFly.Move, MoveUpdate);
        brain.SetOnStay(EFly.Attack, AttackUpdate);
    }

    void MoveUpdate()
    {
        if (groundPatrol)
        {
            _rigidbody.linearVelocity = new Vector2(direction.x * speed, _rigidbody.linearVelocityY);

            if (DetectGroundCollision())
            {
                FlipHorizontal();
            }
        }
        else
        {
            _rigidbody.linearVelocity = direction * speed;

            if (DetectFlyCollision())
            {
                ChangeFlyDirection();
            }
        }

        if (IsPlayerCloseByDistance(attackDistance))
        {
            brain.ChangeState(EFly.Attack);
        }
    }

    void AttackUpdate()
    {
        Vector2 dirAttack = Player.position - transform.position;

        if (groundPatrol)
        {
            float dirX = Mathf.Abs(dirAttack.x) > 0.05f ? Mathf.Sign(dirAttack.x) : direction.x;
            _rigidbody.linearVelocity = new Vector2(dirX * speed, _rigidbody.linearVelocityY);
        }
        else
        {
            dirAttack.Normalize();
            _rigidbody.linearVelocity = dirAttack * speed;
        }

        timerToShoot += Time.deltaTime;
        if (timerToShoot >= 1.5f)
        {
            Fire?.Invoke();
            timerToShoot = 0f;
        }

        if (!IsPlayerCloseByDistance(attackDistance))
        {
            brain.ChangeState(EFly.Move);
        }
    }

    bool DetectGroundCollision()
    {
        lateralHit = Physics2D.OverlapCircle(LateralPoint.position, radiusDetectWalls, Ground);
        downHit = Physics2D.OverlapCircle(DownPoint.position, radiusDetectWalls, Ground);
        return lateralHit || !downHit;
    }

    bool DetectFlyCollision()
    {
        upHit = Physics2D.OverlapCircle(UpPoint.position, radiusDetectWalls, Ground);
        lateralHit = Physics2D.OverlapCircle(LateralPoint.position, radiusDetectWalls, Ground);
        downHit = Physics2D.OverlapCircle(DownPoint.position, radiusDetectWalls, Ground);
        return upHit || lateralHit || downHit;
    }

    void FlipHorizontal()
    {
        direction.x = -direction.x;

        Transform visual = transform.Find("SkeletonVisual");
        if (visual != null)
        {
            Vector3 scale = visual.localScale;
            scale.x = Mathf.Abs(scale.x) * (direction.x > 0f ? 1f : -1f);
            visual.localScale = scale;
        }
    }

    void ChangeFlyDirection()
    {
        if (lateralHit)
        {
            transform.Rotate(0f, 180f, 0f);
            direction.x = -direction.x;
        }

        if (upHit && direction.y > 0f)
        {
            direction.y = -direction.y;
        }

        if (downHit && direction.y < 0f)
        {
            direction.y = -direction.y;
        }
    }

    bool IsPlayerCloseByDistance(float distance)
    {
        if (Player == null)
        {
            return false;
        }

        float d = Vector2.Distance(transform.position, Player.position);
        return d < distance;
    }
}
