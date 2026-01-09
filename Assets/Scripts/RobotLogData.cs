using System.Collections.Generic;

[System.Serializable]
public class RobotLogData
{
    public long timestamp;
    public MovementLogData movement;
    public List<RaycastLogData> scans;
}
