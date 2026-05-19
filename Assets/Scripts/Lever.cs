using UnityEngine;

public class Lever : MonoBehaviour
{
    [SerializeField] MovingPlatform _targetPlatform;
    [SerializeField] Color _baseColor = new Color(0.35f, 0.22f, 0.12f, 1f);
    [SerializeField] Color _postColor = new Color(0.55f, 0.55f, 0.6f, 1f);
    [SerializeField] Color _handleOffColor = new Color(0.85f, 0.2f, 0.2f, 1f);
    [SerializeField] Color _handleOnColor = new Color(0.3f, 0.95f, 0.4f, 1f);

    static Sprite _rectSprite;

    SpriteRenderer _handleRenderer;
    Transform _handleTransform;
    bool _activated;

    public bool IsActivated => _activated;

    void Awake()
    {
        BuildVisual();
        SpriteRenderer baseRenderer = GetComponent<SpriteRenderer>();
        if (baseRenderer != null) baseRenderer.enabled = false;
    }

    void BuildVisual()
    {
        EnsureSprite();

        if (transform.Find("LeverBase") == null)
        {
            GameObject baseObject = new GameObject("LeverBase");
            baseObject.transform.SetParent(transform, false);
            baseObject.transform.localScale = new Vector3(0.55f, 0.18f, 1f);
            SpriteRenderer baseRenderer = baseObject.AddComponent<SpriteRenderer>();
            baseRenderer.sprite = _rectSprite;
            baseRenderer.color = _baseColor;
            baseRenderer.sortingOrder = 12;
        }

        if (transform.Find("LeverPost") == null)
        {
            GameObject postObject = new GameObject("LeverPost");
            postObject.transform.SetParent(transform, false);
            postObject.transform.localScale = new Vector3(0.08f, 0.45f, 1f);
            postObject.transform.localPosition = new Vector3(0f, 0.22f, 0f);
            SpriteRenderer postRenderer = postObject.AddComponent<SpriteRenderer>();
            postRenderer.sprite = _rectSprite;
            postRenderer.color = _postColor;
            postRenderer.sortingOrder = 13;
        }

        Transform handleTf = transform.Find("LeverHandle");
        if (handleTf == null)
        {
            GameObject handleObject = new GameObject("LeverHandle");
            handleObject.transform.SetParent(transform, false);
            handleObject.transform.localScale = new Vector3(0.22f, 0.22f, 1f);
            handleObject.transform.localPosition = new Vector3(-0.15f, 0.5f, 0f);
            handleObject.transform.localRotation = Quaternion.Euler(0f, 0f, 35f);
            _handleRenderer = handleObject.AddComponent<SpriteRenderer>();
            _handleRenderer.sprite = _rectSprite;
            _handleRenderer.color = _handleOffColor;
            _handleRenderer.sortingOrder = 14;
            _handleTransform = handleObject.transform;
        }
        else
        {
            _handleRenderer = handleTf.GetComponent<SpriteRenderer>();
            _handleTransform = handleTf;
        }
    }

    static void EnsureSprite()
    {
        if (_rectSprite != null) return;
        Texture2D texture = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        texture.SetPixels(pixels);
        texture.Apply();
        _rectSprite = Sprite.Create(texture, new Rect(0f, 0f, 4f, 4f), new Vector2(0.5f, 0.5f), 4f);
    }

    public bool Use()
    {
        if (_activated) return false;
        _activated = true;

        if (_targetPlatform != null) _targetPlatform.Activate();

        if (_handleRenderer != null) _handleRenderer.color = _handleOnColor;
        if (_handleTransform != null)
        {
            _handleTransform.localPosition = new Vector3(0.15f, 0.5f, 0f);
            _handleTransform.localRotation = Quaternion.Euler(0f, 0f, -35f);
        }
        return true;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = _activated ? new Color(0.3f, 0.95f, 0.4f, 0.5f) : new Color(0.85f, 0.2f, 0.2f, 0.5f);
        Gizmos.DrawSphere(transform.position + Vector3.up * 0.3f, 0.3f);
    }
}
