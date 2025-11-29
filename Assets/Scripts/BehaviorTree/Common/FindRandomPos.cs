using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;

[TaskCategory("Colony")]
public class FindRandomPos : Action
{
    [SerializeField] private SharedVector3 _result;
    [SerializeField] private LayerMask _blockingMask;
    [SerializeField] private float _radius = 10f;
    [SerializeField] private float _levelHalfSize = 75f;
    [SerializeField] private float _checkRadius = 1f;
    [SerializeField] private int _maxTries = 100;

    public override TaskStatus OnUpdate()
    {
        var pos = TryGetRandomPos(transform.position);
        if (!pos.HasValue)
            return TaskStatus.Failure;

        _result.Value = pos.Value;
        return TaskStatus.Success;
    }

    private Vector3? TryGetRandomPos(Vector3 origin)
    {
        for (int i = 0; i < _maxTries; i++)
        {
            Vector2 offset2D = Random.insideUnitCircle * _radius;

            float x = Mathf.Clamp(origin.x + offset2D.x, -_levelHalfSize, _levelHalfSize);
            float z = Mathf.Clamp(origin.z + offset2D.y, -_levelHalfSize, _levelHalfSize);

            var pos = new Vector3(x, 0f, z);

            var colliders = Physics.OverlapSphere(pos, _checkRadius, _blockingMask);
            if (colliders.Length == 0)
                return pos;
        }

        return null;
    }
}