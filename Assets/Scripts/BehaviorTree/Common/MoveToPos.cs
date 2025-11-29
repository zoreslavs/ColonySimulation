using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine.AI;
using UnityEngine;

[TaskCategory("Colony/Movement")]
public class MoveToPos : Action
{
    [SerializeField] private SharedVector3 _targetPos;
    [SerializeField] private float _stopDistance = 1f;

    private NavMeshAgent _agent;
    private Animator _animator;

    public override void OnAwake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _animator = GetComponent<Animator>();
    }

    public override void OnStart()
    {
        if (_agent == null)
            return;

        _agent.isStopped = false;
        _agent.SetDestination(_targetPos.Value);

        if (_animator != null)
            _animator.SetBool("isWalking", true);
    }

    public override TaskStatus OnUpdate()
    {
        if (_agent == null)
            return TaskStatus.Failure;

        _agent.SetDestination(_targetPos.Value);

        if (ColonyUtils.IsInRange(transform.position, _targetPos.Value, _stopDistance))
        {
            _agent.isStopped = true;

            if (_animator != null)
                _animator.SetBool("isWalking", false);

            return TaskStatus.Success;
        }

        return TaskStatus.Running;
    }
}