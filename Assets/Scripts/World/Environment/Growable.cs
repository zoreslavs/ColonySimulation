using UnityEngine;
using DG.Tweening;

public class Growable : MonoBehaviour
{
    [SerializeField] private float _startScale = 0.1f;
    [SerializeField] private float _growDuration = 10f;

    private Vector3 _targetScale;
    private Tween _tween;

    public float GrowProgress
    {
        get
        {
            if (_tween != null && _tween.active)
                return _tween.ElapsedDirectionalPercentage();

            return 1f;
        }
    }

    private void Awake()
    {
        _targetScale = transform.localScale;
        transform.localScale = _targetScale * _startScale;
    }

    private void Start()
    {
        _tween = transform.DOScale(_targetScale, _growDuration);
    }
}