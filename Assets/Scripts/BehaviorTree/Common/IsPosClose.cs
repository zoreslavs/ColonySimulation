using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;

[TaskCategory("Colony")]
public class IsPosClose : Conditional
{
    [SerializeField] private SharedFloat _distance;
    [SerializeField] private SharedVector3 _targetPos;

    public override TaskStatus OnUpdate()
    {
        var pos = _targetPos.Value;
        return Vector3.Distance(transform.position, pos) <= _distance.Value ? TaskStatus.Success : TaskStatus.Failure;
    }
}