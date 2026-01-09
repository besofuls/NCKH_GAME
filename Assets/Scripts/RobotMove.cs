using UnityEngine;

public class RobotMove : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void MoveForward()
    {
        // di chuyển thẳng theo hướng hiện tại (up)
        rb.linearVelocity = transform.up * moveSpeed;
    }

    public void Stop()
    {
        rb.linearVelocity = Vector2.zero;
    }

    // Xoay 90 độ
    public void Turn(bool isRight)
    {
        float angle = isRight ? -10f : 10f;
        // xoay rigi tránh lỗi
        rb.MoveRotation(rb.rotation + angle);
    }

    // Gizmos debug hướng
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + transform.up * 1.5f);
    }
}