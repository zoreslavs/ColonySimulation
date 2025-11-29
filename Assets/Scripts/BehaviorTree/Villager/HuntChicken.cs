using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine.AI;
using UnityEngine;

[TaskCategory("Villager")]
public class HuntChicken : Action
{
    [SerializeField] private SharedTransform _targetChicken;
    [SerializeField] private float _catchRange = 1f;
    [SerializeField] private float _slaughterDuration = 5f;

    private Villager _villager;
    private NavMeshAgent _agent;
    private Animator _animator;

    private float? _slaughterStartTime;

    public override void OnAwake()
    {
        _villager = GetComponent<Villager>();
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
    }

    public override void OnStart()
    {
        _slaughterStartTime = null;

        if (_targetChicken.Value != null)
        {
            _agent.isStopped = false;
            _agent.SetDestination(_targetChicken.Value.position);
            _animator.SetBool("isWalking", true);
        }
    }

    public override TaskStatus OnUpdate()
    {
        if (_targetChicken.Value == null)
            return TaskStatus.Failure;

        if (_slaughterStartTime == null)
            return HandleChasePhase();

        return HandleSlaughterPhase();
    }

    // ---------------------------------------------------
    // CHASE PHASE
    // ---------------------------------------------------

    private TaskStatus HandleChasePhase()
    {
        Transform target = _targetChicken.Value;

        _agent.SetDestination(target.position);

        if (!ColonyUtils.IsInRange(transform.position, target.position, _catchRange))
            return TaskStatus.Running;

        BeginSlaughter(target);
        return TaskStatus.Running;
    }

    private void BeginSlaughter(Transform target)
    {
        _slaughterStartTime = Time.time;

        _agent.isStopped = true;
        _animator.SetBool("isWalking", false);
        _animator.SetBool("isChopping", true);

        if (target.TryGetComponent(out NavMeshAgent chickenAgent))
            chickenAgent.isStopped = true;

        if (target.TryGetComponent(out BehaviorTree bt))
            bt.DisableBehavior();

        if (target.TryGetComponent(out Chicken chicken))
            chicken.IsBurningEnergy = false;
    }

    // ---------------------------------------------------
    // SLAUGHTER PHASE
    // ---------------------------------------------------

    private TaskStatus HandleSlaughterPhase()
    {
        Transform target = _targetChicken.Value;

        if (target == null)
            return TaskStatus.Failure;

        float elapsed = Time.time - _slaughterStartTime.Value;
        if (elapsed < _slaughterDuration)
        {
            transform.LookAt(target);
            return TaskStatus.Running;
        }

        FinishSlaughter(target);
        return TaskStatus.Success;
    }

    private void FinishSlaughter(Transform target)
    {
        _animator.SetBool("isChopping", false);

        _villager.CarriedItem = ItemTypes.Meat;

        if (target != null)
            Object.Destroy(target.gameObject);
    }
}