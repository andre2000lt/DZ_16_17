using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    private const float DistanceToReact = 1.5f;

    private IPatrolBehaviour _patrolBehaviour;
    private IReactBehaviour _reactBehaviour;

    private Transform _heroTransform;

    private void Update()
    {
        if (IsTargetInReactZone())
            React();
        else
            Patrol();
    }

    public void Init(IPatrolBehaviour patrolBehavior, IReactBehaviour reactBehaviour, Transform heroTransform)
    {
        _patrolBehaviour = patrolBehavior;
        _reactBehaviour = reactBehaviour;

        _heroTransform = heroTransform;
    }

    private void Patrol()
    {
        _patrolBehaviour.PatrolZone();
    }

    private void React()
    {
        _reactBehaviour.ReactToTarget();
    }

    private bool IsTargetInReactZone()
    {
        float distance = Vector3.Distance(transform.position, _heroTransform.position);
        return distance <= DistanceToReact;
    }
}