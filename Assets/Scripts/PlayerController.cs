using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float speed = 6f;
    [SerializeField] float jumpForce = 10f;
    [SerializeField] float airJumpMultiplier = 0.82f;
    [SerializeField] float acceleration = 55f;
    [SerializeField] float deceleration = 70f;
    [SerializeField] float coyoteTime = 0.15f;
    [SerializeField] float jumpBufferTime = 0.15f;
    [SerializeField] float jumpCutMultiplier = 0.55f;
    [SerializeField] float jumpHoldBoost = 11f;
    [SerializeField] float jumpHoldMaxTime = 0.12f;
    [SerializeField] float jumpHoldMaxVelocityMultiplier = 1.08f;
    [SerializeField] int extraJumps = 1;
    [SerializeField] float fallGravityMultiplier = 1.35f;
    [SerializeField] InputActionAsset inputActionsAsset;

    Rigidbody2D body;
    CheckGround checkGround;
    InputActionMap playerMap;
    InputAction moveAction;
    InputAction jumpAction;

    Vector2 input;
    float speedMultiplier = 1f;
    float jumpMultiplier = 1f;
    float powerUpTimer;
    float coyoteTimer;
    float jumpBufferTimer;
    float jumpHoldTimer;
    int jumpsRemaining;

    SpriteRenderer rootSpriteRenderer;
    SpriteRenderer spriteRenderer;
    Sprite fallbackSprite;
    Sprite[] idleFrames;
    Sprite[] runFrames;
    Sprite[] jumpFrames;
    Sprite[] fallFrames;
    Sprite[] currentFrames;
    string currentAnimation;
    int frameIndex;
    float frameTimer;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        checkGround = GetComponentInChildren<CheckGround>();
        rootSpriteRenderer = GetComponent<SpriteRenderer>();

        if (rootSpriteRenderer != null)
        {
            fallbackSprite = rootSpriteRenderer.sprite;
        }

        if (inputActionsAsset != null)
        {
            playerMap = inputActionsAsset.FindActionMap("Player", false);
            if (playerMap != null)
            {
                moveAction = playerMap.FindAction("Move", false);
                jumpAction = playerMap.FindAction("Jump", false);
            }
        }

        idleFrames = LoadFrames("Valkyrie/Idle");
        runFrames = LoadFrames("Valkyrie/Run");
        jumpFrames = LoadFrames("Valkyrie/Jump");
        fallFrames = LoadFrames("Valkyrie/Fall");
        SetupVisualRenderer();
    }

    void OnEnable()
    {
        playerMap?.Enable();
    }

    void OnDisable()
    {
        playerMap?.Disable();
    }

    void Update()
    {
        if (powerUpTimer > 0)
        {
            powerUpTimer -= Time.deltaTime;
            if (powerUpTimer <= 0)
            {
                speedMultiplier = 1f;
                jumpMultiplier = 1f;
            }
        }

        if (moveAction != null)
        {
            input = moveAction.ReadValue<Vector2>();
        }

        bool isGrounded = checkGround != null && checkGround.isGrounded;

        if (isGrounded)
        {
            coyoteTimer = coyoteTime;
            jumpsRemaining = extraJumps;
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        if (jumpAction != null && jumpAction.WasPressedThisFrame())
        {
            jumpBufferTimer = jumpBufferTime;
        }
        else
        {
            jumpBufferTimer -= Time.deltaTime;
        }

        if (jumpBufferTimer > 0f)
        {
            if (coyoteTimer > 0f)
            {
                Saltar();
                jumpBufferTimer = 0f;
                coyoteTimer = 0f;
            }
            else if (jumpsRemaining > 0)
            {
                Saltar();
                jumpBufferTimer = 0f;
                jumpsRemaining--;
            }
        }

        if (jumpAction != null && jumpAction.WasReleasedThisFrame() && body != null && body.linearVelocityY > 0f)
        {
            body.linearVelocity = new Vector2(body.linearVelocityX, body.linearVelocityY * jumpCutMultiplier);
        }

        if (spriteRenderer != null && Mathf.Abs(input.x) > 0.01f)
        {
            spriteRenderer.flipX = input.x < 0;
        }

        UpdateSprite(isGrounded);
    }

    void FixedUpdate()
    {
        if (body == null)
        {
            return;
        }

        float targetX = input.x * speed * speedMultiplier;
        float velocityX = body.linearVelocityX;
        float accel = Mathf.Abs(targetX) > 0.01f ? acceleration : deceleration;
        float newX = Mathf.MoveTowards(velocityX, targetX, accel * Time.fixedDeltaTime);
        body.linearVelocity = new Vector2(newX, body.linearVelocityY);

        if (jumpHoldTimer > 0f && jumpAction != null && jumpAction.IsPressed() && body.linearVelocityY > 0f)
        {
            jumpHoldTimer -= Time.fixedDeltaTime;
            body.linearVelocity += Vector2.up * jumpHoldBoost * jumpMultiplier * Time.fixedDeltaTime;

            float maxUpVelocity = jumpForce * jumpMultiplier * jumpHoldMaxVelocityMultiplier;
            if (body.linearVelocityY > maxUpVelocity)
            {
                body.linearVelocity = new Vector2(body.linearVelocityX, maxUpVelocity);
            }
        }

        if (body.linearVelocityY < 0f && fallGravityMultiplier > 1f)
        {
            body.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallGravityMultiplier - 1f) * body.gravityScale * Time.fixedDeltaTime;
        }
    }

    public void ApplyPowerUp(float duration, float newSpeedMultiplier, float newJumpMultiplier)
    {
        speedMultiplier = newSpeedMultiplier;
        jumpMultiplier = newJumpMultiplier;
        powerUpTimer = duration;

        if (body != null)
        {
            float dir = Mathf.Abs(input.x) > 0.01f ? Mathf.Sign(input.x) : Mathf.Sign(body.linearVelocityX);
            if (Mathf.Abs(dir) < 0.01f)
            {
                dir = spriteRenderer != null && spriteRenderer.flipX ? -1f : 1f;
            }

            body.linearVelocity = new Vector2(dir * speed * newSpeedMultiplier, body.linearVelocityY);
        }
    }

    void Saltar()
    {
        if (body == null)
        {
            return;
        }

        bool groundJump = coyoteTimer > 0f || (checkGround != null && checkGround.isGrounded);
        float force = jumpForce * jumpMultiplier;
        if (!groundJump)
        {
            force *= airJumpMultiplier;
        }

        body.linearVelocity = new Vector2(body.linearVelocityX, force);
        jumpHoldTimer = jumpHoldMaxTime;
    }

    void UpdateSprite(bool isGrounded)
    {
        if (spriteRenderer == null || body == null)
        {
            return;
        }

        if (!isGrounded && body.linearVelocityY > 0.1f)
        {
            PlayAnimation("Jump", jumpFrames, 10f);
        }
        else if (!isGrounded)
        {
            PlayAnimation("Fall", fallFrames, 8f);
        }
        else if (Mathf.Abs(input.x) > 0.1f)
        {
            PlayAnimation("Run", runFrames, 12f);
        }
        else
        {
            PlayAnimation("Idle", idleFrames, 8f);
        }
    }

    Sprite[] LoadFrames(string path)
    {
        Sprite[] frames = Resources.LoadAll<Sprite>(path);
        Array.Sort(frames, (a, b) => string.Compare(a.name, b.name, StringComparison.Ordinal));
        return frames;
    }

    void SetupVisualRenderer()
    {
        bool hasValkyrieFrames = idleFrames.Length > 0 || runFrames.Length > 0 || jumpFrames.Length > 0 || fallFrames.Length > 0;
        if (!hasValkyrieFrames)
        {
            spriteRenderer = rootSpriteRenderer;
            return;
        }

        if (rootSpriteRenderer != null)
        {
            rootSpriteRenderer.enabled = false;
        }

        Transform visual = transform.Find("PlayerVisual");
        if (visual == null)
        {
            GameObject visualObject = new GameObject("PlayerVisual");
            visual = visualObject.transform;
            visual.SetParent(transform);
        }

        visual.localPosition = new Vector3(0f, -0.38f, 0f);
        visual.localScale = new Vector3(0.24f, 0.24f, 1f);

        spriteRenderer = visual.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            spriteRenderer = visual.gameObject.AddComponent<SpriteRenderer>();
        }

        spriteRenderer.sortingOrder = 15;
        spriteRenderer.sprite = idleFrames.Length > 0 ? idleFrames[0] : fallbackSprite;
    }

    void PlayAnimation(string animationName, Sprite[] frames, float framesPerSecond)
    {
        if (frames == null || frames.Length == 0)
        {
            if (fallbackSprite != null)
            {
                spriteRenderer.sprite = fallbackSprite;
            }
            return;
        }

        if (currentAnimation != animationName)
        {
            currentAnimation = animationName;
            currentFrames = frames;
            frameIndex = 0;
            frameTimer = 0f;
        }

        frameTimer += Time.deltaTime;
        if (frameTimer >= 1f / framesPerSecond)
        {
            frameTimer = 0f;
            frameIndex = (frameIndex + 1) % frames.Length;
        }

        spriteRenderer.sprite = currentFrames[frameIndex];
    }
}
