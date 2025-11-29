using UnityEngine;
using System;

public abstract class Destroyable : MonoBehaviour
{
    public event Action<Destroyable> OnDestroyed;

    protected bool _isDestroyed;

    public virtual void DestroySelf()
    {
        if (_isDestroyed)
            return;

        _isDestroyed = true;
        OnDestroyed?.Invoke(this);
        Destroy(gameObject);
    }
}