using UnityEngine.AI;
using UnityEngine.UI;
using UnityEngine;

public class Chicken : Destroyable
{
    [SerializeField] private GameObject _chickenPrefab;
    [SerializeField] private Slider _fullnessSlider;

    [SerializeField] private float _moveSpeed = 3.5f;
    [SerializeField] private float _detectionRange = 10f;
    [SerializeField] private float _baseEnergyBurn = 0.25f;
    [SerializeField] private float _energyPerSpeed = 0.1f;
    [SerializeField] private float _energyPerRange = 0.025f;
    [SerializeField] private float _fullness = 1f;

    private float _timeSinceLastPregnancy;
    private bool _isBurningEnergy = true;

    private ParticleSystem _particleSystem;
    private NavMeshAgent _agent;

    public float Fullness
    {
        get => _fullness;
        set
        {
            _fullness = Mathf.Clamp01(value);
            if (_fullnessSlider != null)
                _fullnessSlider.value = _fullness;

            if (_fullness <= 0f)
                DestroySelf();
        }
    }

    public bool IsBurningEnergy
    {
        get => _isBurningEnergy;
        set => _isBurningEnergy = value;
    }

    public float DetectionRange
    {
        get => _detectionRange;
        set => _detectionRange = Mathf.Max(0f, value);
    }

    public float TimeSinceLastPregnancy
    {
        get => _timeSinceLastPregnancy;
        set => _timeSinceLastPregnancy = Mathf.Max(0f, value);
    }

    public float MoveSpeed
    {
        get => _moveSpeed;
        set
        {
            _moveSpeed = Mathf.Max(0f, value);
            if (_agent != null)
                _agent.speed = _moveSpeed;
        }
    }

    private void Awake()
    {
        _particleSystem = GetComponentInChildren<ParticleSystem>();
        
        if (TryGetComponent(out _agent))
            _agent.speed = _moveSpeed;
    }

    private void Update()
    {
        float energyBurnRate = _moveSpeed * _energyPerSpeed + _detectionRange * _energyPerRange;
        _timeSinceLastPregnancy += Time.deltaTime;

        if (_isBurningEnergy)
            Fullness -= Time.deltaTime * (_baseEnergyBurn + energyBurnRate) / 60f;
    }

    public void SpawnBabies(Chicken partner)
    {
        _timeSinceLastPregnancy = 0f;

        var instance = Instantiate(_chickenPrefab, transform.position, Quaternion.identity, transform.parent);
        if (instance == null || !instance.TryGetComponent<Chicken>(out var chick))
            return;

        chick.Fullness = 0.25f;
        chick.DetectionRange = _detectionRange + Random.Range(-2f, 2f);
        chick.MoveSpeed = _moveSpeed + Random.Range(-0.3f, 0.3f);

        Fullness -= 0.3f;
    }

    public void PlayMatingEffect(float duration)
    {
        if (_particleSystem == null)
            return;

        _particleSystem.Play();
        Invoke(nameof(StopMatingEffect), duration);
    }

    public void StopMatingEffect()
    {
        if (_particleSystem == null)
            return;

        _particleSystem.Stop();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 1f, 1f, 0.25f);
        Gizmos.DrawSphere(transform.position, _detectionRange);
        Gizmos.color = Color.white;
    }
}