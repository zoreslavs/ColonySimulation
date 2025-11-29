using BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Villager")]
public class EatMeat : Action
{
    private Villager _villager;

    public override void OnAwake()
    {
        _villager = GetComponent<Villager>();
    }

    public override TaskStatus OnUpdate()
    {
        if (_villager == null || _villager.CarriedItem != ItemTypes.Meat)
            return TaskStatus.Failure;

        _villager.EatMeat();
        return TaskStatus.Success;
    }
}