using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class MovingPlatform : MonoBehaviour
{
    [Tooltip("Desplazamiento relativo al Transform inicial al que viaja la plataforma.")]
    [SerializeField] Vector2 _endOffset = new Vector2(0f, -3f);
    [SerializeField] float _speed = 2.5f;
    [SerializeField] float _waitTime = 0.4f;
    [SerializeField] bool _startActive = true;
    [SerializeField] bool _autoLoop = true;
    [SerializeField] Vector2 _visualSize = new Vector2(2.2f, 0.35f);
    [SerializeField] Color _topColor = new Color(0.78f, 0.55f, 0.28f, 1f);
    [SerializeField] Color _bodyColor = new Color(0.45f, 0.28f, 0.15f, 1f);

    static Sprite _rectSprite;

    Rigidbody2D _body;
    Vector2 _startPoint;
    Vector2 _endPoint;
    Vector2 _currentTarget;
    Vector2 _otherTarget;
    float _waitTimer;
    bool _active;

    public bool IsActive => _active;

    void Awake()
    {
        _body = GetComponent<Rigidbody2D>();
        _body.bodyType = RigidbodyType2D.Kinematic;
        _body.gravityScale = 0f;
        _body.interpolation = RigidbodyInterpolation2D.Interpolate;
        _body.useFullKinematicContacts = true;

        BuildVisual();
        ConfigureCollider();

        _startPoint = transform.position;
        _endPoint = _startPoint + _endOffset;
        _body.position = _startPoint;
        _currentTarget = _endPoint;
        _otherTarget = _startPoint;
        _active = _startActive;
    }

    void BuildVisual()
    {
        SpriteRenderer baseRenderer = GetComponent<SpriteRenderer>();
        if (baseRenderer != null)
        {
            baseRenderer.enabled = false;
        }

        EnsureSprite();

        Transform existingBody = transform.Find("PlatformBody");
        if (existingBody == null)
        {
            GameObject bodyObject = new GameObject("PlatformBody");
            bodyObject.transform.SetParent(transform, false);
            SpriteRenderer bodyRenderer = bodyObject.AddComponent<SpriteRenderer>();
            bodyRenderer.sprite = _rectSprite;
            bodyRenderer.color = _bodyColor;
            bodyRenderer.sortingOrder = 9;
            bodyObject.transform.localScale = new Vector3(_visualSize.x, _visualSize.y, 1f);
        }

        Transform existingTop = transform.Find("PlatformTop");
        if (existingTop == null)
        {
            GameObject topObject = new GameObject("PlatformTop");
            topObject.transform.SetParent(transform, false);
            SpriteRenderer topRenderer = topObject.AddComponent<SpriteRenderer>();
            topRenderer.sprite = _rectSprite;
            topRenderer.color = _topColor;
            topRenderer.sortingOrder = 10;
            float topHeight = _visualSize.y * 0.28f;
            topObject.transform.localScale = new Vector3(_visualSize.x, topHeight, 1f);
            topObject.transform.localPosition = new Vector3(0f, _visualSize.y * 0.5f - topHeight * 0.5f, 0f);
        }
    }

    void ConfigureCollider()
    {
        BoxCollider2D box = GetComponent<BoxCollider2D>();
        if (box == null)
        {
            return;
        }
        box.offset = Vector2.zero;
        box.size = _visualSize;
    }

    static void EnsureSprite()
    {
        if (_rectSprite != null)
        {
            return;
        }
        Texture2D texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++)
        {
            pixels[i] = Color.white;
        }
        texture.SetPixels(pixels);
        texture.Apply();
        _rectSprite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
    }

    public void Activate()
    {
        _active = true;
    }

    void FixedUpdate()
    {
        if (!_active)
        {
            return;
        }

        if (_waitTimer > 0f)
        {
            _waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector2 newPosition = Vector2.MoveTowards(_body.position, _currentTarget, _speed * Time.fixedDeltaTime);
        _body.MovePosition(newPosition);

        if (Vector2.Distance(newPosition, _currentTarget) < 0.001f)
        {
            if (!_autoLoop)
            {
                _active = false;
                return;
            }

            (_currentTarget, _otherTarget) = (_otherTarget, _currentTarget);
            _waitTimer = _waitTime;
        }
    }

    void OnCollisionEnter2D(Collision2D collision) { TryAttach(collision.collider); }
    void OnCollisionStay2D(Collision2D collision) { TryAttach(collision.collider); }
    void OnCollisionExit2D(Collision2D collision) { TryDetach(collision.collider); }

    void TryAttach(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;
        if (player.transform.position.y < transform.position.y) return;
        if (player.transform.parent != transform)
        {
            player.transform.SetParent(transform, true);
        }
    }

    void TryDetach(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;
        if (player.transform.parent == transform)
        {
            player.transform.SetParent(null, true);
        }
    }

    void OnDrawGizmos()
    {
        Vector3 start = Application.isPlaying ? (Vector3)_startPoint : transform.position;
        Vector3 end = start + (Vector3)_endOffset;
        Gizmos.color = new Color(1f, 0.9f, 0.2f, 0.8f);
        Gizmos.DrawLine(start, end);
        Gizmos.DrawWireSphere(start, 0.2f);
        Gizmos.DrawWireSphere(end, 0.2f);
    }
}
