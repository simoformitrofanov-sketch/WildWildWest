using UnityEngine;

[RequireComponent(typeof(Player))]
public sealed class PlayerView : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private float _smoothing = 0.1f;

    private Player _player;

    private void Awake()
    {
        _player = GetComponent<Player>();
    }

    private void OnEnable()
    {
        _player.MovementUpdated += OnMovementUpdated;
        _player.ShootRequested += OnShootRequested;
    }

    private void OnDisable()
    {
        _player.MovementUpdated -= OnMovementUpdated;
        _player.ShootRequested -= OnShootRequested;
    }

    private void OnMovementUpdated(Vector2 movement)
    {
        _animator.SetFloat(AnimatorParameters.MoveX, movement.x, _smoothing, Time.deltaTime);
        _animator.SetFloat(AnimatorParameters.MoveY, movement.y, _smoothing, Time.deltaTime);
    }

    private void OnShootRequested()
    {
        _animator.SetTrigger(AnimatorParameters.Shoot);
    }
}
