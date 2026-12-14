using UnityEngine;

public class ShiftSceneVisuals : MonoBehaviour
{
    [Header("Window Tint")]
    public SpriteRenderer[] windowTints;

    public void SetDark(bool dark)
    {
        if (windowTints == null)
        {
            return;
        }

        foreach (SpriteRenderer window in windowTints)
        {
            if (window != null)
            {
                window.enabled = dark;
            }
        }
    }

}
