using System.Collections.Generic;
using UnityEngine;

public class SpawPoint : MonoBehaviour
{
    [SerializeField] private EnemyBehavior _enemyPrefab;
    [SerializeField] private ParticleSystem _dieEffectPrefab;

    [SerializeField] private Hero _hero;

    [SerializeField] private List<Transform> _targets;

    [SerializeField] private PatrolTypes _patrolType;
    [SerializeField] private ReactTypes _reactType;

    private IPatrolBehaviour _patrolBehaviour;
    private IReactBehaviour _reactBehaviour;

    private void Awake()
    {
        EnemyBehavior enemy = Instantiate(_enemyPrefab, transform.position, Quaternion.identity);

        switch (_patrolType)
        {
            case PatrolTypes.Passive:
                _patrolBehaviour = new PassivePatrol();

                break;

            case PatrolTypes.TargetPatrol:
                _patrolBehaviour = new PatrolWithTargets(enemy.transform, _targets);

                break;

            case PatrolTypes.RandomDirection:
                _patrolBehaviour = new RandomDirectionPatrol(enemy.transform);

                break;

            default:
                _patrolBehaviour = new PassivePatrol();

                break;
        }

        switch (_reactType)
        {
            case ReactTypes.Attack:
                _reactBehaviour = new AttackBechaviour(enemy.transform, _hero.transform);

                break;

            case ReactTypes.RunOff:
                _reactBehaviour = new RunOffBehsviour(enemy.transform, _hero.transform);

                break;

            case ReactTypes.Die:
                ParticleSystem dieEffect = Instantiate(_dieEffectPrefab, transform.position, Quaternion.identity);

                _reactBehaviour = new DieBehaviour(enemy.gameObject, dieEffect);

                break;

            default:
                _reactBehaviour = new AttackBechaviour(enemy.transform, _hero.transform);

                break;
        }

        enemy.Init(_patrolBehaviour, _reactBehaviour, _hero.transform);
    }
}