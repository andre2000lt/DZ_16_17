using System.Collections.Generic;
using UnityEngine;

public class PatrolWithTargets : IPatrolBehaviour
{
    private const float MinDistanceToTarget = 0.1f;
    private const float _speed = 0.6f;

    private readonly Queue<Transform> _targetQueue = new();

    private Transform _unitTransform;
    private Transform _currentTarget;

    public PatrolWithTargets(Transform unitTransform, List<Transform> targets)
    {
        _unitTransform = unitTransform;

        foreach (Transform target in targets)
        {
            _targetQueue.Enqueue(target);
        }

        ChangeTarget();
    }

    public void PatrolZone()
    {
        Vector3 direction = _currentTarget.position - _unitTransform.position;
        float distance = direction.magnitude;

        if (distance < MinDistanceToTarget) ChangeTarget();

        _unitTransform.Translate(direction.normalized * (_speed * Time.deltaTime), Space.World);
    }

    private void ChangeTarget()
    {
        _currentTarget = _targetQueue.Dequeue();
        _targetQueue.Enqueue(_currentTarget);
    }
}