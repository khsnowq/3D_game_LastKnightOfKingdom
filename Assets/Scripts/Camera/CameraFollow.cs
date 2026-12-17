using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [SerializeField]
    private Vector3 offset =
        new Vector3(0f, 8f, -8f);

    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private float targetHeight = 1f;

    [Header("Collision Settings")]
    [SerializeField] private LayerMask obstacleLayers;
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private float collisionPadding = 0.2f;

    [Header("Camera Bounds")]
    [SerializeField] private bool useCameraBounds = false;
    [SerializeField] private BoxCollider cameraBounds;

    private Vector3 velocity = Vector3.zero;

    private void Start()
    {
        if (target == null && Player.Instance != null) target = Player.Instance.transform;
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        desiredPosition = ClampToBounds(desiredPosition);

        transform.position = GetSafePosition(desiredPosition);
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        desiredPosition = ClampToBounds(desiredPosition);

        Vector3 safePosition =
            GetSafePosition(desiredPosition);

        Vector3 smoothedPosition = Vector3.SmoothDamp(
            transform.position,
            safePosition,
            ref velocity,
            smoothTime
        );

        smoothedPosition = ClampToBounds(smoothedPosition);

        Vector3 finalPosition =
            GetSafePosition(smoothedPosition);

        if ((finalPosition - smoothedPosition)
            .sqrMagnitude > 0.0001f)
        {
            velocity = Vector3.zero;
        }

        transform.position = finalPosition;
    }

    private Vector3 ClampToBounds(Vector3 position)
    {
        if (!useCameraBounds || cameraBounds == null)
            return position;

        Bounds bounds = cameraBounds.bounds;

        position.x = Mathf.Clamp(
            position.x,
            bounds.min.x,
            bounds.max.x
        );

        position.z = Mathf.Clamp(
            position.z,
            bounds.min.z,
            bounds.max.z
        );

        return position;
    }

    private Vector3 GetSafePosition(Vector3 desiredPosition)
    {
        Vector3 targetPoint =
            target.position + Vector3.up * targetHeight;

        Vector3 direction = desiredPosition - targetPoint;

        float distance = direction.magnitude;

        if (distance <= 0.001f)
            return desiredPosition;

        direction.Normalize();

        if (Physics.SphereCast(
            targetPoint,
            collisionRadius,
            direction,
            out RaycastHit hit,
            distance,
            obstacleLayers,
            QueryTriggerInteraction.Ignore))
        {
            float safeDistance = Mathf.Max(
                0f,
                hit.distance - collisionPadding
            );

            return targetPoint + direction * safeDistance;
        }

        return desiredPosition;
    }
}
