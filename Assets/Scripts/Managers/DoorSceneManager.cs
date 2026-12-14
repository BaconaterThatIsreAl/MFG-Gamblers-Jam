using UnityEngine;

public class DoorSceneManager : MonoBehaviour
{
    [Header("Closing UI")]
    public CanvasGroup overlay;
    public GameObject reviewPage;

    void Awake()
    {
        ResetClosingVisuals();
    }

    public void ResetClosingVisuals()
    {
        if (overlay != null)
        {
            overlay.alpha = 0f;
            overlay.blocksRaycasts = false;
            overlay.interactable = false;
            overlay.gameObject.SetActive(true);
        }

        if (reviewPage != null)
        {
            reviewPage.SetActive(false);
        }
    }

    public void ContinueToCalendar()
    {
        if (ShiftManager.instance == null)
        {
            Debug.Log("It's broken. Fix it");
            return;
        }

        ShiftManager.instance.CalendarReturn();
    }
}
