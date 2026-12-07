using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PhysicsHandFollower : MonoBehaviour
{
    [Header("Tracking Target")]
    [SerializeField] private Transform targetController;

    [Header("Physics Follow Tuning")]
    [SerializeField] private float positionStrength = 40f;
    [SerializeField] private float rotationStrength = 40f;
    [SerializeField] private float maxDistanceBeforeTeleport = 0.6f;

    [Header("Local Offsets")]
    [SerializeField] private Vector3 posOffest;
    [SerializeField] private Vector3 rotOffest;

    private Rigidbody _rb;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.maxAngularVelocity = 50f;
    }

    private void Start()
    {
        if (targetController != null)
        {
            GetTargetPose(out Vector3 targetPos, out Quaternion targetRot);
            transform.SetPositionAndRotation(targetPos, targetRot);
        }
    }

    private void FixedUpdate()
    {
        if (targetController == null) return;

        GetTargetPose(out Vector3 targetPos, out Quaternion targetRot);

        // Snap back if hand gets stuck behind geometry and player walks away
        if (Vector3.Distance(_rb.position, targetPos) > maxDistanceBeforeTeleport)
        {
            _rb.position = targetPos;
            _rb.rotation = targetRot;
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            return;
        }

        // Velocity-based position tracking
        Vector3 positionDelta = targetPos - _rb.position;
        _rb.linearVelocity = positionDelta * positionStrength;

        // Angular velocity-based rotation tracking
        Quaternion rotationDelta = targetRot * Quaternion.Inverse(_rb.rotation);
        rotationDelta.ToAngleAxis(out float angleInDegrees, out Vector3 rotationAxis);

        if (angleInDegrees > 180f)
            angleInDegrees -= 360f;

        if (Mathf.Abs(angleInDegrees) > 0.01f)
        {
            Vector3 angularDisplacement = rotationAxis * (angleInDegrees * Mathf.Deg2Rad);
            _rb.angularVelocity = angularDisplacement * rotationStrength;
        }
        else
        {
            _rb.angularVelocity = Vector3.zero;
        }
    }

    private void GetTargetPose(out Vector3 targetPos, out Quaternion targetRot)
    {
        targetPos = targetController.TransformPoint(posOffest);
        targetRot = targetController.rotation * Quaternion.Euler(rotOffest);
    }
}