using BehaviorDesigner.Runtime.Tasks;
using UnityEngine.AI;
using UnityEngine;

[TaskCategory("Villager")]
public class DeliverItemToStorage : Action
{
    [SerializeField] private float _stopDistance = 6f;

    private Villager _villager;
    private Storage _storage;
    private NavMeshAgent _agent;
    private Animator _animator;

    public override void OnAwake()
    {
        _villager = GetComponent<Villager>();
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
        _storage = Object.FindObjectOfType<Storage>();
    }

    public override void OnStart()
    {
        if (_agent == null || _storage == null)
            return;

        _agent.isStopped = false;
        _agent.SetDestination(_storage.transform.position);

        if (_animator != null)
            _animator.SetBool("isWalking", true);
    }

    public override TaskStatus OnUpdate()
    {
        if (_villager == null || _storage == null || _agent == null)
            return TaskStatus.Failure;

        if (!ColonyUtils.IsInRange(transform.position, _storage.transform.position, _stopDistance))
            return TaskStatus.Running;

        _agent.isStopped = true;

        if (_animator != null)
            _animator.SetBool("isWalking", false);

        if (_villager.CarriedItem == ItemTypes.Wood)
            _storage.Wood++;
        else if (_villager.CarriedItem == ItemTypes.Meat)
            _storage.Meat++;

        _villager.CarriedItem = ItemTypes.None;

        return TaskStatus.Success;
    }
}