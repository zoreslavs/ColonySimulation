using UnityEngine.UI;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private Slider _speedSlider;
    [SerializeField] private LayerMask _blockingBuildLayerMask;
    [SerializeField] private LayerMask _groundLayerMask;

    private Storage _storage;
    private Camera _camera;

    private void Awake()
    {
        _storage = FindObjectOfType<Storage>();
        _camera = Camera.main;
    }

    public void OnGameSpeedChanged()
    {
        if (_speedSlider == null)
            return;

        Time.timeScale = _speedSlider.value;
    }

    private void Update()
    {
        if (!Input.GetMouseButtonDown(0))
            return;

        if (_camera == null)
            return;

        var ray = _camera.ScreenPointToRay(Input.mousePosition);

        if (!Physics.Raycast(ray, out var hit, 999f, _groundLayerMask))
            return;

        var clickPos = hit.point;
        var colliders = Physics.OverlapSphere(clickPos, 1f, _blockingBuildLayerMask);

        if (colliders.Length > 0)
        {
            ColonyUtils.ShowScreenMessage("Position blocked");
            return;
        }

        if (_storage == null || _storage.Wood <= 0)
        {
            ColonyUtils.ShowScreenMessage("Missing Resources: 1 Wood");
            return;
        }

        _storage.Wood--;
    }
}