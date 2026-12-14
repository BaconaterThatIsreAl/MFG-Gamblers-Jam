using UnityEngine;

public class Door : MonoBehaviour
{
    public ShiftManager shiftManager;

    void OnMouseDown()
    {
        if (ShiftManager.instance != null)
        {
            ShiftManager.instance.DoorClick();
        }
        else
        {
            Debug.LogWarning("ShiftManager is NOT there ahhhh");
        }
    }
}
