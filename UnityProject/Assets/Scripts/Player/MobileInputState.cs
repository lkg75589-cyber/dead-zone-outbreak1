using UnityEngine;

public static class MobileInputState
{
    public static Vector2 Move { get; set; }
    public static Vector2 Look { get; set; }
    public static bool SprintHeld { get; set; }

    public static Vector2 ConsumeLook()
    {
        Vector2 value = Look;
        Look = Vector2.zero;
        return value;
    }

    public static void ClearLook()
    {
        Look = Vector2.zero;
    }
}
