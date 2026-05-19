using UnityEngine;

public class SkeletonSpawner : MonoBehaviour
{
    [SerializeField] GameObject _skeletonSource;
    [SerializeField] float _minSpawnX = 18f;
    [SerializeField] Vector2[] _extraPositions =
    {
        new Vector2(22f, -1f),
        new Vector2(35f, -1f),
        new Vector2(50f, -1f),
        new Vector2(65f, -1f),
        new Vector2(28f, 8f),
    };

    void Start()
    {
        if (_skeletonSource == null)
        {
            return;
        }

        for (int i = 0; i < _extraPositions.Length; i++)
        {
            Vector2 position = _extraPositions[i];
            if (position.x < _minSpawnX)
            {
                continue;
            }

            GameObject clone = Instantiate(_skeletonSource, position, Quaternion.identity);
            clone.SetActive(true);
            clone.name = $"Skeleton_{position.x:0}";
        }

        _skeletonSource.SetActive(false);
    }
}
