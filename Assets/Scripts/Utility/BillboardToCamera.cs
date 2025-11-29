using UnityEngine;

public class BillboardToCamera : MonoBehaviour
{
    [Tooltip("Camera this object should face. If not set, Camera.main will be used.")]
    [SerializeField] private Camera _targetCamera;

    private Transform _cameraTransform;

    private void Awake()
    {
        if (_targetCamera == null)
            _targetCamera = Camera.main;

        if (_targetCamera != null)
        {
            _cameraTransform = _targetCamera.transform;
        }
        else
        {
            Debug.LogWarning($"{nameof(BillboardToCamera)} on {gameObject.name} could not find a camera to face.");
        }
    }

    private void LateUpdate()
    {
        if (_cameraTransform == null)
            return;

        transform.rotation = _cameraTransform.rotation;
    }
}