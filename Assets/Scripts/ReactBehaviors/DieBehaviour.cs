using UnityEngine;

public class DieBehaviour : IReactBehaviour
{
    private ParticleSystem _dieEffect;
    private GameObject _unit;

    public DieBehaviour(GameObject unit, ParticleSystem dieEffect)
    {
        _unit = unit;

        _dieEffect = dieEffect;
    }

    public void ReactToTarget()
    {
        _dieEffect.transform.position = _unit.transform.position;
        _dieEffect.Play();

        _unit.SetActive(false);
    }
}