using BehaviorDesigner.Runtime.Tasks;
using UnityEngine;

[TaskCategory("Villager")]
public class IsCarryingItem : Conditional
{
    [SerializeField] private ItemTypes _item;

    private Villager _villager;

    public override void OnAwake()
    {
        _villager = GetComponent<Villager>();
    }

    public override TaskStatus OnUpdate()
    {
        if (_villager == null)
            return TaskStatus.Failure;

        return _villager.CarriedItem == _item ? TaskStatus.Success : TaskStatus.Failure;
    }
}