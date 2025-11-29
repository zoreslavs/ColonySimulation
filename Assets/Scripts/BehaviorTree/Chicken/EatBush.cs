using BehaviorDesigner.Runtime.Tasks;
using BehaviorDesigner.Runtime;
using UnityEngine;

[TaskCategory("Chicken")]
public class EatBush : Action
{
    [SerializeField] private SharedTransform _bushTransform;
    [SerializeField] private float _eatSpeed = 0.2f;

    private Chicken _chicken;
    private Animator _animator;
    private Bush _bush;

    public override void OnAwake()
    {
        _chicken = GetComponent<Chicken>();
        _animator = GetComponent<Animator>();
    }

    public override void OnStart()
    {
        _bush = null;

        if (_bushTransform.Value != null)
            _bushTransform.Value.TryGetComponent(out _bush);

        if (_animator != null)
            _animator.SetBool("isEating", _bush != null);
    }

    public override TaskStatus OnUpdate()
    {
        if (_chicken == null || _bush == null)
        {
            StopEating();
            return TaskStatus.Failure;
        }

        float amount = Mathf.Min(_eatSpeed * Time.deltaTime, _bush.FoodValue);
        if (amount > 0f)
        {
            _chicken.Fullness += amount;
            _bush.FoodValue -= amount;
        }

        if (_chicken.Fullness >= 1f || _bush.FoodValue <= 0f)
        {
            StopEating();
            return TaskStatus.Success;
        }

        return TaskStatus.Running;
    }

    private void StopEating()
    {
        if (_animator != null)
            _animator.SetBool("isEating", false);
    }
}