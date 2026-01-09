using System.Collections.Generic;
using UnityEngine;

public class RaycastSensor : MonoBehaviour
{
    public float scanDistance = 5f;
    public LayerMask obstacleLayer;
    public int rayCount = 9;
    public float fieldOfView = 90f;

    //FUNCTION
    public List<RaycastResult> Scan()
    {
        List<RaycastResult> results = new List<RaycastResult>();

        float angleStep = fieldOfView / (rayCount - 1);
        float startAngle = -fieldOfView / 2;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + angleStep * i;
            Vector2 direction = Quaternion.Euler(0, 0, angle) * transform.up;

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                direction,
                scanDistance,
                obstacleLayer
            );

            results.Add(new RaycastResult
            {
                angle = angle,
                hit = hit.collider != null,
                distance = hit.collider != null ? hit.distance : scanDistance
            });
        }

        return results;
    }

    //  VISUALIZATION
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        float angleStep = fieldOfView / (rayCount - 1);
        float startAngle = -fieldOfView / 2;

        for (int i = 0; i < rayCount; i++)
        {
            float angle = startAngle + angleStep * i;
            Vector2 direction = Quaternion.Euler(0, 0, angle) * transform.up;

            Gizmos.DrawLine(
                transform.position,
                transform.position + (Vector3)(direction * scanDistance)
            );
        }
    }
}
