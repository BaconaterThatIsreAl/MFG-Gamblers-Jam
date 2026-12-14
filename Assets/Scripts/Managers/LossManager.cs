using UnityEngine;
using UnityEngine.SceneManagement;

public class LossManager : MonoBehaviour
{
    public string endScene = "Die";
    private bool townFailed = false;

    public void LossOfReources()
    {
        if (townFailed)
        {
            return;
        }

        townFailed = true;

        SceneManager.LoadScene(endScene);
    }


}
