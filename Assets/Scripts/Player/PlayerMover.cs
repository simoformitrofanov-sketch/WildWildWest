using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMover : MonoBehaviour
{
    private const float GroundedVerticalSpeed = -2f;

    [SerializeField] private float _speed;

    private float _verticalSpeed;
    private CharacterController _controller;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    public void Move(Vector3 direction)
    {
        if (_controller.isGrounded)
        {
            _verticalSpeed = GroundedVerticalSpeed;
        }
        else
        {
            _verticalSpeed += Physics.gravity.y * Time.deltaTime;
        }

        Vector3 velocity = direction * _speed;
        velocity.y = _verticalSpeed;

        Vector3 displacement = velocity * Time.deltaTime;

        _controller.Move(displacement);
    }

    public void Rotate(Quaternion rotation)
    {
        transform.rotation = rotation;
    }
}
