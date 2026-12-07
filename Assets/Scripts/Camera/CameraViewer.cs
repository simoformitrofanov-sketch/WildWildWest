using UnityEngine;

public class CameraViewer : MonoBehaviour
{
    [SerializeField] private Transform _target;
    [SerializeField] private Transform _camera;
    [SerializeField] private float _distance = 8f;
    [SerializeField] private float _sensitivity = 0.15f;
    [SerializeField] private float _initialPitch = 20f;
    [SerializeField] private float _minPitch = -20f;
    [SerializeField] private float _maxPitch = 65f;
    [SerializeField] private LayerMask _obstacleMask;
    [SerializeField] private float _collisionRadius = 0.2f;
    [SerializeField] private float _collisionPadding = 0.05f;

    private float _yaw;
    private float _pitch;

    public Quaternion HorizontalRotation => Quaternion.Euler(0f, _yaw, 0f);

    private void Awake()
    {
        _yaw = _target.eulerAngles.y;
        _pitch = Mathf.Clamp(_initialPitch, _minPitch, _maxPitch);

        _camera.localPosition = Vector3.back * _distance;
        _camera.localRotation = Quaternion.identity;

        transform.position = _target.position;
        ApplyRotation();
    }

    private void LateUpdate()
    {
        transform.position = _target.position;
        UpdateCameraDistance();
    }

    public void Look(Vector2 delta)
    {
        _yaw += delta.x * _sensitivity;
        _pitch -= delta.y * _sensitivity;
        _pitch = Mathf.Clamp(_pitch, _minPitch, _maxPitch);

        ApplyRotation();
    }

    private void ApplyRotation()
    {
        transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
    }

    private void UpdateCameraDistance()
    {
        float localDistance = _distance;

        if (Physics.SphereCast(
            transform.position,
            _collisionRadius,
            -transform.forward,
            out RaycastHit hit,
            _distance,
            _obstacleMask,
            QueryTriggerInteraction.Ignore))
        {
            localDistance = Mathf.Max(
                0f, hit.distance - _collisionPadding);
        }

        _camera.localPosition = Vector3.back * localDistance;
    }
}
