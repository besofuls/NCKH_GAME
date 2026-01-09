using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq; // Cần thêm cái này để xử lý mảng nhanh gọn

public class RobotLogger : MonoBehaviour
{
    public RaycastSensor sensor;
    public float logInterval = 0.2f;

    void Start()
    {
        StartCoroutine(LogRoutine());
    }

    IEnumerator LogRoutine()
    {
        while (true)
        {
            LogSimpleSnapshot();
            yield return new WaitForSeconds(logInterval);
        }
    }

    void LogSimpleSnapshot()
    {
        // Lấy danh sách kết quả quét
        var results = sensor.Scan();

        // Chuyển đổi list kết quả thành mảng số float (chỉ lấy distance)
        // Nếu chạm vật -> lấy khoảng cách thực. Nếu không -> lấy max distance
        float[] distances = results.Select(r => r.distance).ToArray();

        // In ra dạng chuỗi mảng: [5, 5, 3.2, 5, 1.5, 5]
        string logString = "[" + string.Join(", ", distances) + "]";

        Debug.Log(logString);

        GrpcHubClient.Instance?.SendSensorLog(logString);
    }
}