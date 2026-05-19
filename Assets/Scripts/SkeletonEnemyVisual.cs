using System;
using UnityEngine;

public class SkeletonEnemyVisual : MonoBehaviour
{
    [SerializeField] float framesPerSecond = 8f;
    [SerializeField] float visualScale = 0.22f;
    [SerializeField] float feetOffsetY = -0.55f;
    [SerializeField] bool invertFacing = true;

    SpriteRenderer _spriteRenderer;
    Sprite[] _idleFrames;
    Sprite[] _walkFrames;
    string _currentAnimation;
    int _frameIndex;
    float _frameTimer;

    void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        transform.localScale = new Vector3(visualScale, visualScale, 1f);
        transform.localPosition = new Vector3(0f, feetOffsetY, 0f);

        CircleCollider2D bodyCollider = GetComponentInParent<CircleCollider2D>();
        if (bodyCollider != null)
        {
            bodyCollider.radius = 0.5f;
            bodyCollider.offset = new Vector2(0f, -0.5f);
        }

        _idleFrames = LoadFrames("Skeleton/Idle");
        _walkFrames = LoadFrames("Skeleton/Walking");

        if (_idleFrames.Length > 0)
        {
            _spriteRenderer.sprite = _idleFrames[0];
        }

        _spriteRenderer.sortingOrder = 8;
    }

    void Update()
    {
        Rigidbody2D body = GetComponentInParent<Rigidbody2D>();
        if (body == null)
        {
            return;
        }

        bool isMoving = body.linearVelocity.sqrMagnitude > 0.1f;
        if (isMoving)
        {
            if (Mathf.Abs(body.linearVelocity.x) > 0.05f)
            {
                bool movingLeft = body.linearVelocity.x < 0f;
                _spriteRenderer.flipX = invertFacing ? !movingLeft : movingLeft;
            }

            PlayAnimation("Walk", _walkFrames);
        }
        else
        {
            PlayAnimation("Idle", _idleFrames);
        }
    }

    Sprite[] LoadFrames(string path)
    {
        Sprite[] frames = Resources.LoadAll<Sprite>(path);
        Array.Sort(frames, (a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
        return frames;
    }

    void PlayAnimation(string animationName, Sprite[] frames)
    {
        if (frames == null || frames.Length == 0)
        {
            return;
        }

        if (_currentAnimation != animationName)
        {
            _currentAnimation = animationName;
            _frameIndex = 0;
            _frameTimer = 0f;
        }

        _frameTimer += Time.deltaTime;
        if (_frameTimer >= 1f / framesPerSecond)
        {
            _frameTimer = 0f;
            _frameIndex = (_frameIndex + 1) % frames.Length;
        }

        _spriteRenderer.sprite = frames[_frameIndex];
    }
}
