using UnityEngine;

public sealed class PlayerArmAimer : MonoBehaviour
{
    [SerializeField] private Animator _animator;
    [SerializeField] private Transform _muzzle;
    [SerializeField] private Vector3 _rotationOffset;

    private CameraViewer _cameraViewer;
    private Transform _upperArm;
    private Transform _shoulder;

    private void LateUpdate()
    {
        CorrectShoulder();

        Quaternion cameraRotation = _cameraViewer.Rotation;
        AimArm(cameraRotation);
        StabilizeRevolver(cameraRotation);
    }

    public void Initialize(CameraViewer cameraViewer)
    {
        _cameraViewer = cameraViewer;
        _upperArm = _animator.GetBoneTransform(HumanBodyBones.RightUpperArm);
        _shoulder = _animator.GetBoneTransform(HumanBodyBones.RightShoulder);
    }

    private void CorrectShoulder()
    {
        float rightStrafeWeight = Mathf.Clamp01(_animator.GetFloat(AnimatorParameters.MoveX) - Mathf.Abs(_animator.GetFloat(AnimatorParameters.MoveY)));

        Vector3 shoulderDirection = _upperArm.position - _shoulder.position;
        Vector3 shoulderSideDirection = Vector3.ProjectOnPlane(shoulderDirection, transform.forward);
        Quaternion shoulderCorrection = Quaternion.FromToRotation(shoulderDirection, shoulderSideDirection);

        _shoulder.rotation = Quaternion.Slerp(Quaternion.identity, shoulderCorrection, rightStrafeWeight) * _shoulder.rotation;
    }

    private void AimArm(Quaternion cameraRotation)
    {
        _upperArm.rotation = cameraRotation * Quaternion.Euler(_rotationOffset) * _upperArm.localRotation;
    }

    private void StabilizeRevolver(Quaternion cameraRotation)
    {
        Vector3 muzzleDirection = Vector3.ProjectOnPlane(_muzzle.forward, cameraRotation * Vector3.right);
        Quaternion muzzleRotation = Quaternion.LookRotation(muzzleDirection, cameraRotation * Vector3.up);

        _upperArm.rotation = muzzleRotation * Quaternion.Inverse(_muzzle.rotation) * _upperArm.rotation;
    }
}
