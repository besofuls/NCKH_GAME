using UnityEngine;

public class RobotMovementTracker : MonoBehaviour
{
    private Vector3 lastPosition;

    void Start()
    {
        lastPosition = transform.position;
    }

    public float GetDeltaDistance()
    {
        float delta = Vector3.Distance(transform.position, lastPosition);
        lastPosition = transform.position;
        return delta;
    }
}
