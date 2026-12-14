using UnityEngine;

public class RadioObject : MonoBehaviour
{
    void OnMouseDown()
    {
        if (RadioManager.Instance != null)
        {
            RadioManager.Instance.NextTrack();
        }
    }
}