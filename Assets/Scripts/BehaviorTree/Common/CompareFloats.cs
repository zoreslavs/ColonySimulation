using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;

public class CompareFloats : Conditional
{
    public enum ComparisonType
    {
        GreaterEqual,
        Greater,
        Equal,
        Lesser,
        LesserEqual
    }

    public ComparisonType _comparisonType;
    public SharedFloat _valueA;
    public SharedFloat _valueB;

    public override TaskStatus OnUpdate()
    {
        return _comparisonType switch
        {
            ComparisonType.GreaterEqual => _valueA.Value >= _valueB.Value ? TaskStatus.Success : TaskStatus.Failure,
            ComparisonType.Greater => _valueA.Value > _valueB.Value ? TaskStatus.Success : TaskStatus.Failure,
            ComparisonType.Equal => _valueA.Value == _valueB.Value ? TaskStatus.Success : TaskStatus.Failure,
            ComparisonType.Lesser => _valueA.Value < _valueB.Value ? TaskStatus.Success : TaskStatus.Failure,
            ComparisonType.LesserEqual => _valueA.Value <= _valueB.Value ? TaskStatus.Success : TaskStatus.Failure,
            _ => TaskStatus.Failure,
        };
    }
}