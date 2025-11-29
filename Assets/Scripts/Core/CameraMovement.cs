using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 15f;
    [SerializeField] private float _scrollSpeed = 15f;

    public Vector3 Position
    {
        get => transform.position;
        set
        {
            value.y = Mathf.Clamp(value.y, 5f, 60f);
            transform.position = value;
        }
    }

    private void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        float scroll = Input.GetAxisRaw("Mouse ScrollWheel");

        if (horizontal != 0f || vertical != 0f)
            Position += _moveSpeed * Time.deltaTime * new Vector3(horizontal, 0f, vertical);

        if (scroll != 0f)
            Position -= _scrollSpeed * scroll * Vector3.up;
    }
}