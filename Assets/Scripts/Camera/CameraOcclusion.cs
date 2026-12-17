using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class CameraOcclusion : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private LayerMask fadeableLayers;
    [SerializeField, Min(0f)] private float targetHeight = 1.2f;
    [SerializeField, Min(0.01f)] private float detectionRadius = 0.45f;

    private Collider[] hits = new Collider[32];
    private HashSet<FadeableObstacle> previous = new HashSet<FadeableObstacle>();
    private HashSet<FadeableObstacle> current = new HashSet<FadeableObstacle>();

    private void LateUpdate()
    {
        Player player = Player.Instance;
        if (player == null || !player.gameObject.activeInHierarchy)
        {
            ReleaseObstacles();
            return;
        }

        Vector3 target = player.transform.position + Vector3.up * targetHeight;
        Vector3 cameraPosition = transform.position;
        current.Clear();

        // Detect every obstacle between the knight and the actual camera,
        // including triggers and colliders overlapping either endpoint.
        int count;
        do
        {
            count = Physics.OverlapCapsuleNonAlloc(
                target, cameraPosition, detectionRadius, hits,
                fadeableLayers, QueryTriggerInteraction.Collide);

            if (count < hits.Length) break;
            Array.Resize(ref hits, hits.Length * 2);
        }
        while (true);

        for (int i = 0; i < count; i++)
        {
            Collider hit = hits[i];
            hits[i] = null;

            if (hit == null) continue;
            FadeableObstacle obstacle = hit.GetComponentInParent<FadeableObstacle>();
            if (obstacle != null && obstacle.isActiveAndEnabled)
                current.Add(obstacle);
        }

        foreach (FadeableObstacle obstacle in previous)
        {
            if (obstacle != null && !current.Contains(obstacle))
                obstacle.SetOccluded(false);
        }

        foreach (FadeableObstacle obstacle in current)
        {
            obstacle.SetOccluded(true);
        }

        // Reuse both sets instead of allocating every frame.
        HashSet<FadeableObstacle> temp = previous;
        previous = current;
        current = temp;
        current.Clear();
    }

    private void ReleaseObstacles()
    {
        foreach (FadeableObstacle obstacle in previous)
        {
            if (obstacle != null)
                obstacle.SetOccluded(false);
        }

        previous.Clear();
        current.Clear();
    }

    private void OnDisable()
    {
        ReleaseObstacles();
    }
}
