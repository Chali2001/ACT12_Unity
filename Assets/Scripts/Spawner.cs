using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] GameObject _coinPrefab;
    [SerializeField] float _spawnInterval = 0.2f;
    [SerializeField] int _maxCoins = 20;

    float _timer;
    int _spawnedCount;

    void Update()
    {
        if (_coinPrefab == null || _spawnedCount >= _maxCoins)
        {
            return;
        }

        _timer += Time.deltaTime;
        if (_timer >= _spawnInterval)
        {
            _timer = 0f;
            Instantiate(_coinPrefab, transform.position, Quaternion.identity);
            _spawnedCount++;
        }
    }
}
