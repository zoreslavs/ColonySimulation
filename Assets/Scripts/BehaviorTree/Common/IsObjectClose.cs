using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;

[TaskCategory("Colony")]
public class IsObjectClose : Conditional
{
    [SerializeField] private SharedFloat _searchRange;
    [SerializeField] private SharedTransform _result;
    [SerializeField] private string _tag;

    public override TaskStatus OnUpdate()
    {
        var closest = ColonyUtils.FindClosestWithTag(transform, _searchRange.Value, _tag);
        if (closest == null)
            return TaskStatus.Failure;

        _result.Value = closest;
        return TaskStatus.Success;
    }
}