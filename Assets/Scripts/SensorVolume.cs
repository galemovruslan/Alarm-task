using System;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class SensorVolume : MonoBehaviour
{
    [SerializeField] private BoxCollider _boxCollider;
    [SerializeField] private Color _gizmoColor = new Color(1f, 0f, 0f, 0.3f);

    public event Action<bool> Triggered;

    private void OnTriggerEnter(Collider other)
    {
        Triggered?.Invoke(true);
    }

    private void OnTriggerExit(Collider other)
    {
        Triggered?.Invoke(false);
    }

    private void OnDrawGizmos()
    {
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = _gizmoColor;
        Gizmos.DrawCube(Vector3.zero, Vector3.one);
    }
}
