using System;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class CoinManager : MonoBehaviour
{
    static CoinManager _instance;
    public static CoinManager Instance { get { return _instance; } }
    public static Action OnAddPoints;

    [SerializeField] float _amount;
    public float Amount { get { return _amount; } }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
    }

    void OnDestroy()
    {
        if (_instance == this)
        {
            _instance = null;
        }
    }

    public void AddCoin(float coinValue)
    {
        _amount += coinValue;
        OnAddPoints?.Invoke();
    }
}
