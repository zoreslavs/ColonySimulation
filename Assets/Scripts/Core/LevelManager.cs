using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Transform _groundPlane;
    [SerializeField] private Transform _charsContainer;
    [SerializeField] private Transform _itemsContainer;
    [SerializeField] private GameObject _bushPrefab;
    [SerializeField] private GameObject _treePrefab;
    [SerializeField] private GameObject _chickenPrefab;
    [SerializeField] private LayerMask _blockingLayerMask;
    [SerializeField] private Vector2 _levelSize;

    [SerializeField] private int _initialChickenCount = 15;
    [SerializeField] private int _treesPerMinute = 5;
    [SerializeField] private int _bushesPerMinute = 20;
    [SerializeField] private int _maxTrees = 20;
    [SerializeField] private int _maxBushes = 80;
    [SerializeField] private float _spawnIntervalSeconds = 30f;

    private readonly List<Destroyable> _trees = new();
    private readonly List<Destroyable> _bushes = new();

    private float _spawnTimer;

    private void Awake()
    {
        _groundPlane.localScale = new Vector3(_levelSize.x / 10f, 1f, _levelSize.y / 10f);
        _spawnTimer = _spawnIntervalSeconds;
    }

    private void Start()
    {
        for (int i = 0; i < _initialChickenCount; i++)
        {
            SpawnAtRandomLocation(_chickenPrefab, true);
        }

        SpawnInitialTrees();
        SpawnInitialBushes();
    }

    private void Update()
    {
        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= _spawnIntervalSeconds)
        {
            _spawnTimer = 0f;
            SpawnTreesOverTime();
            SpawnBushesOverTime();
        }
    }

    private void SpawnInitialTrees()
    {
        for (int i = 0; i < _maxTrees; i++)
        {
            if (_trees.Count >= _maxTrees)
                break;

            var instance = SpawnAtRandomLocation(_treePrefab);
            if (instance == null)
                continue;

            if (!instance.TryGetComponent<Tree>(out var tree))
                continue;

            tree.OnDestroyed += OnTreeDestroyed;
            _trees.Add(tree);
        }
    }

    private void SpawnInitialBushes()
    {
        int initialBushCount = _maxBushes / 2;

        for (int i = 0; i < initialBushCount; i++)
        {
            if (_bushes.Count >= _maxBushes)
                break;

            var instance = SpawnAtRandomLocation(_bushPrefab);
            if (instance == null)
                continue;

            if (!instance.TryGetComponent<Bush>(out var bush))
                continue;

            bush.OnDestroyed += OnBushDestroyed;
            _bushes.Add(bush);
        }
    }

    private void SpawnTreesOverTime()
    {
        int countPerInterval = _treesPerMinute / 2;

        for (int i = 0; i < countPerInterval; i++)
        {
            if (_trees.Count >= _maxTrees)
                break;

            var instance = SpawnAtRandomLocation(_treePrefab);
            if (instance == null)
                continue;

            if (!instance.TryGetComponent<Tree>(out var tree))
                continue;

            tree.OnDestroyed += OnTreeDestroyed;
            _trees.Add(tree);
        }
    }

    private void SpawnBushesOverTime()
    {
        int countPerInterval = _bushesPerMinute / 2;

        for (int i = 0; i < countPerInterval; i++)
        {
            if (_bushes.Count >= _maxBushes)
                break;

            var instance = SpawnAtRandomLocation(_bushPrefab);
            if (instance == null)
                continue;

            if (!instance.TryGetComponent<Bush>(out var bush))
                continue;

            bush.OnDestroyed += OnBushDestroyed;
            _bushes.Add(bush);
        }
    }

    private GameObject SpawnAtRandomLocation(GameObject prefab, bool isChar = false)
    {
        if (prefab == null)
            return null;

        var collider = prefab.GetComponent<Collider>();
        float radius = 0f;
        Vector3 colliderCenter = Vector3.zero;

        if (collider != null)
        {
            radius = Mathf.Max(collider.bounds.extents.x, collider.bounds.extents.z);
            colliderCenter = collider.bounds.center;
        }

        for (int i = 0; i < 20; i++)
        {
            float x = Random.Range(-_levelSize.x + 1f, _levelSize.x - 1f) / 2f;
            float z = Random.Range(-_levelSize.y + 1f, _levelSize.y - 1f) / 2f;
            var position = new Vector3(x, 0f, z);

            var colliders = Physics.OverlapSphere(position + colliderCenter, radius, _blockingLayerMask);

            if (colliders.Length == 0)
                return Instantiate(prefab, position, Quaternion.identity, (isChar ? _charsContainer : _itemsContainer));
        }

        Debug.LogWarning($"Failed to spawn {prefab.name}");
        return null;
    }

    private void OnBushDestroyed(Destroyable sender)
    {
        if (sender != null)
            sender.OnDestroyed -= OnBushDestroyed;

        _bushes.Remove(sender);
    }

    private void OnTreeDestroyed(Destroyable sender)
    {
        if (sender != null)
            sender.OnDestroyed -= OnTreeDestroyed;

        _trees.Remove(sender);
    }
}