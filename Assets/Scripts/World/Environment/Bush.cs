using UnityEngine;
using DG.Tweening;

public class Bush : Destroyable
{
    [SerializeField] private float _foodValue = 0.5f;

    public float FoodValue
    {
        get => _foodValue;
        set
        {
            _foodValue = Mathf.Max(0, value);
            if (_foodValue <= 0)
                DestroySelf();
        }
    }

    public override void DestroySelf()
    {
        if (_isDestroyed)
            return;

        transform.DOKill();
        base.DestroySelf();
    }
}