using UnityEngine;

public class InputReader : MonoBehaviour
{
    private PlayerControls _controls;

    public Vector2 Move => _controls.Gameplay.Move.ReadValue<Vector2>();
    public Vector2 Look => _controls.Gameplay.Look.ReadValue<Vector2>();

    private void Awake()
    {
        _controls = new PlayerControls();
    }

    private void OnEnable()
    {
        _controls.Gameplay.Enable();
    }

    private void OnDisable()
    {
        _controls.Gameplay.Disable();
    }

    private void OnDestroy()
    {
        _controls.Dispose();
    }
}
