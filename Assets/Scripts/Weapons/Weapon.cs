using System;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField, Min(0f)] private float _range = 100f;
    [SerializeField] private LayerMask _hitMask;

    public event Action<Vector3> Shot;

    public void Shoot(Vector3 endPoint)
    {
        Shot?.Invoke(endPoint);
    }

    public Vector3 GetAimPoint(Ray ray)
    {
        Vector3 endPoint = ray.GetPoint(_range);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            _range,
            _hitMask,
            QueryTriggerInteraction.Ignore))
        {
            endPoint = hit.point;
        }

        return endPoint;
    }
}
