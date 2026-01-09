using UnityEngine;
using UnityEngine.InputSystem;

public class RobotInput : MonoBehaviour
{
    public string GetRotationInput()
    {
        if (Keyboard.current == null)
            return "S";

        if (Keyboard.current.aKey.isPressed)
            return "L";

        if (Keyboard.current.dKey.isPressed)
            return "R";

        return "S";
    }
}
