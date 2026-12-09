using System;
using UnityEngine;

[RequireComponent(typeof(InputReader))]
[RequireComponent(typeof(PlayerMover))]
[RequireComponent(typeof(PlayerArmAimer))]
public class Player : MonoBehaviour
{
    [SerializeField] private CameraViewer _cameraViewer;

    private InputReader _inputReader;
    private PlayerMover _mover;
    private PlayerArmAimer _armAimer;

    public event Action<Vector2> MovementUpdated;
    public event Action ShootRequested;

    private void Awake()
    {
        _inputReader = GetComponent<InputReader>();
        _mover = GetComponent<PlayerMover>();
        _armAimer = GetComponent<PlayerArmAimer>();
        _armAimer.Initialize(_cameraViewer);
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
        Quaternion rotation = _cameraViewer.HorizontalRotation;
        Vector3 worldDirection = CalculateMovementDirection(input, rotation);

        _mover.Rotate(rotation);
        _mover.Move(worldDirection);

        MovementUpdated?.Invoke(input);

        if (_inputReader.FirePressed)
        {
            ShootRequested?.Invoke();
        }
    }

    private Vector3 CalculateMovementDirection(Vector2 input, Quaternion cameraRotation)
    {
        Vector3 direction = new Vector3(input.x, 0f, input.y);
        direction = Vector3.ClampMagnitude(direction, 1f);

        return cameraRotation * direction;
    }
}
