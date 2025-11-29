using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;

[TaskCategory("Villager")]
public class ChopTree : Action
{
    [SerializeField] private SharedTransform _targetTree;
    [SerializeField] private float _duration = 5f;

    private Animator _animator;
    private Villager _villager;
    private float _startTime;

    public override void OnAwake()
    {
        _villager = GetComponent<Villager>();
        _animator = GetComponent<Animator>();
    }

    public override void OnStart()
    {
        _startTime = Time.time;
        if (_animator != null)
            _animator.SetBool("isChopping", true);
    }

    public override TaskStatus OnUpdate()
    {
        if (_villager == null || _targetTree.Value == null)
            return TaskStatus.Failure;

        transform.LookAt(_targetTree.Value, Vector3.up);

        if (Time.time < _startTime + _duration)
            return TaskStatus.Running;

        if (_animator != null)
            _animator.SetBool("isChopping", false);

        if (_targetTree.Value.TryGetComponent<Destroyable>(out var destroyable))
            destroyable.DestroySelf();
        else
            Object.Destroy(_targetTree.Value.gameObject);

        _villager.CarriedItem = ItemTypes.Wood;

        return TaskStatus.Success;
    }
}