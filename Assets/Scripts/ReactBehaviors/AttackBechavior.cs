using UnityEngine;

public class AttackBechaviour : IReactBehaviour
{
    private const float Speed = 2f;

    private Transform _unitTransform;
    private Transform _target;

    public AttackBechaviour(Transform unitTransform, Transform target)
    {
        _unitTransform = unitTransform;
        _target = target;
    }

    public void ReactToTarget()
    {
        Vector3 direction = (_target.position - _unitTransform.position).normalized;
        Vector3 target = new(direction.x, 0, direction.z);

        _unitTransform.Translate(target * (Speed * Time.deltaTime), Space.World);
    }
}