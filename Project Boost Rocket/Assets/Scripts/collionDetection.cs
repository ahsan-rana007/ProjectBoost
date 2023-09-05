using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class collionDetection : MonoBehaviour
{
    public GameManager GM;
    int currentSceneIndex;

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("win"))
        {
            levelWinFunct();
        }
        if(collision.gameObject.CompareTag("obstacle"))
        {
            levelLoseFunct();
        }
    }

    public void levelWinFunct()
    {
        // currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        // currentSceneIndex++;
        GM.Test.temp++;
        if(GM.Test.temp>SceneManager.sceneCountInBuildSettings-1)
        {
           GM.Test.temp=0;
        }
        SceneManager.LoadScene(GM.Test.temp);
    }

    void levelLoseFunct()
    {
        GM.Test.temp = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(GM.Test.temp);
    }


}