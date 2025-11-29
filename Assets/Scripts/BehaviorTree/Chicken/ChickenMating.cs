using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;

[TaskCategory("Chicken")]
public class ChickenMateAction : Action
{
    [SerializeField] private SharedTransform _partner;
    [SerializeField] private float _duration = 3f;

    private Chicken _chicken;
    private float _spawnTime;

    public override void OnAwake()
    {
        _chicken = GetComponent<Chicken>();
    }

    public override void OnStart()
    {
        if (_chicken == null)
            return;

        _chicken.IsBurningEnergy = false;
        _chicken.PlayMatingEffect(_duration);
        _spawnTime = Time.time + _duration;
    }

    public override TaskStatus OnUpdate()
    {
        if (_chicken == null)
            return TaskStatus.Failure;

        if (_partner.Value == null || _chicken.Fullness < 0.5f)
        {
            _chicken.IsBurningEnergy = true;
            return TaskStatus.Failure;
        }

        _chicken.transform.LookAt(_partner.Value);

        if (Time.time < _spawnTime)
            return TaskStatus.Running;

        _chicken.IsBurningEnergy = true;

        if (_partner.Value.TryGetComponent<Chicken>(out var partner))
            _chicken.SpawnBabies(partner);

        return TaskStatus.Success;
    }
}