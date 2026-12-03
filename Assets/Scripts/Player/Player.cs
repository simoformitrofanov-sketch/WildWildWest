using UnityEngine;

[RequireComponent(typeof(InputReader), typeof(PlayerMover))]
public class Player : MonoBehaviour
{
    [SerializeField] private CameraViewer _cameraViewer;

    private InputReader _inputReader;
    private PlayerMover _mover;

    private void Awake()
    {
        _inputReader = GetComponent<InputReader>();
        _mover = GetComponent<PlayerMover>();
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        _cameraViewer.Look(_inputReader.Look);

        Vector2 input = _inputReader.Move;
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        direction = Vector3.ClampMagnitude(direction, 1f);

        Quaternion rotation = _cameraViewer.HorizontalRotation;
        Vector3 worldDirection = rotation * direction;

        _mover.Rotate(rotation);
        _mover.Move(worldDirection);
    }
}
