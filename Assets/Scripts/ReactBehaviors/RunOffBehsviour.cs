using UnityEngine;

public class RunOffBehsviour : IReactBehaviour
{
    private const float Speed = 2.5f;

    private Transform _unitTransform;
    private Transform _targetTransform;

    public RunOffBehsviour(Transform unitTransform, Transform target)
    {
        _unitTransform = unitTransform;
        _targetTransform = target;
    }

    public void ReactToTarget()
    {
        Vector3 direction = _unitTransform.position - _targetTransform.position;
        Vector3 normalizedDirection = new Vector3(direction.x, 0, direction.z).normalized;

        _unitTransform.Translate(normalizedDirection * (Speed * Time.deltaTime), Space.World);
    }
}