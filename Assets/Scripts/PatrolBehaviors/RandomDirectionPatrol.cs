using UnityEngine;

public class RandomDirectionPatrol : IPatrolBehaviour
{
    private const float Speed = 0.3f;
    private const float Timer = 1f;

    private Transform _unitTransform;

    private float _elapsedTime;
    private Vector3 _direction;

    public RandomDirectionPatrol(Transform unitTransform)
    {
        _unitTransform = unitTransform;

        _direction = GetRandomDirection();
    }

    public void PatrolZone()
    {
        _elapsedTime += Time.deltaTime;

        if (_elapsedTime >= Timer)
        {
            _elapsedTime = 0f;
            _direction = GetRandomDirection();
        }

        _unitTransform.Translate(_direction * (Speed * Time.deltaTime), Space.World);
    }

    private Vector3 GetRandomDirection()
    {
        float x = Random.Range(-1f, 1f);
        float z = Random.Range(-1f, 1f);

        Vector3 direction = new(x, 0, z);

        return direction.normalized;
    }
}