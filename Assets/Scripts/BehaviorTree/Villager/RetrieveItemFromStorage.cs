using BehaviorDesigner.Runtime.Tasks;
using UnityEngine.AI;
using UnityEngine;

[TaskCategory("Villager")]
public class RetrieveItemFromStorage : Action
{
    [SerializeField] private ItemTypes _item;
    [SerializeField] private float _stopDistance = 6f;

    private Villager _villager;
    private Storage _storage;
    private NavMeshAgent _agent;
    private Animator _animator;

    public override void OnAwake()
    {
        _villager = GetComponent<Villager>();
        _animator = GetComponent<Animator>();
        _agent = GetComponent<NavMeshAgent>();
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

        bool taken = false;

        if (_item == ItemTypes.Wood && _storage.Wood > 0)
        {
            _storage.Wood--;
            _villager.CarriedItem = ItemTypes.Wood;
            taken = true;
        }
        else if (_item == ItemTypes.Meat && _storage.Meat > 0)
        {
            _storage.Meat--;
            _villager.CarriedItem = ItemTypes.Meat;
            taken = true;
        }

        if (!taken)
            return TaskStatus.Failure;

        return TaskStatus.Success;
    }
}