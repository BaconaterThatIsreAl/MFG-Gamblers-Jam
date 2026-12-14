using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class ButtonManager : MonoBehaviour
{
    public void ChangeScenetoGambling()
    {
        SceneManager.LoadScene(4);
    }

    public void ChangeScenetoForest()
    {
        SceneManager.LoadScene(3);
    }

    public void ChangeScenetoMain()
    {
        SceneManager.LoadScene(1);
    }

    public void ChangeScenetoDoor()
    {
        SceneManager.LoadScene(2);
    }

    public void ChangeScenetoMainMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void ChangeScenetoCalander()
    {
        SceneManager.LoadScene(5);
    }
}
