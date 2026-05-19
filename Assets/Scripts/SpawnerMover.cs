using UnityEngine;

public class SpawnerMover : MonoBehaviour
{
    [SerializeField] Transform _leftPoint;
    [SerializeField] Transform _rightPoint;
    [SerializeField] float _speed = 2f;

    int _direction = 1;

    void Update()
    {
        if (_leftPoint == null || _rightPoint == null)
        {
            return;
        }

        Transform target = _direction > 0 ? _rightPoint : _leftPoint;
        transform.position = Vector3.MoveTowards(transform.position, target.position, _speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            _direction *= -1;
        }
    }
}
