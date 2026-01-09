// using UnityEngine;

// public class RobotController : MonoBehaviour
// {
//     public RobotMove move;
    
//     // Biến trạng thái: True = Đang đi (W), False = Đang dừng (S)
//     private bool isMoving = false; 

//     void Update()
//     {
//         // 1. Xử lý Input trạng thái Di chuyển (W / S)
//         if (Input.GetKeyDown(KeyCode.W))
//         {
//             isMoving = true;
//         }
//         else if (Input.GetKeyDown(KeyCode.S))
//         {
//             isMoving = false;
//         }

//         // 2. Xử lý Input Rẽ hướng (A / D) - Xoay 90 độ
//         if (Input.GetKeyDown(KeyCode.A))
//         {
//             move.Turn(false); // Rẽ Trái
//         }
//         else if (Input.GetKeyDown(KeyCode.D))
//         {
//             move.Turn(true);  // Rẽ Phải
//         }
//     }

//     void FixedUpdate()
//     {
//         // 3. Thực hiện di chuyển dựa trên trạng thái
//         if (isMoving)
//         {
//             move.MoveForward();
//         }
//         else
//         {
//             move.Stop();
//         }
//     }
// }
using UnityEngine;

public class RobotController : MonoBehaviour
{
    public RobotMove move;

    private bool isMoving = false;

    void OnEnable()
    {
        GrpcHubClient.OnAICommand += HandleAICommand;
    }

    void OnDisable()
    {
        GrpcHubClient.OnAICommand -= HandleAICommand;
    }

    // ===== AI COMMAND HANDLER =====
    void HandleAICommand(string command)
    {
        switch (command)
        {
            case "MOVE_START":
                isMoving = true;
                break;

            case "MOVE_STOP":
                isMoving = false;
                break;

            case "TURN_LEFT":
                move.Turn(false);
                break;

            case "TURN_RIGHT":
                move.Turn(true);
                break;
        }
    }

    // ===== MANUAL DEBUG INPUT =====
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W)) isMoving = true;
        if (Input.GetKeyDown(KeyCode.S)) isMoving = false;

        if (Input.GetKeyDown(KeyCode.A)) move.Turn(false);
        if (Input.GetKeyDown(KeyCode.D)) move.Turn(true);
    }

    void FixedUpdate()
    {
        if (isMoving)
            move.MoveForward();
        else
            move.Stop();
    }
}
