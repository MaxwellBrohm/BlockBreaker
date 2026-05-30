using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class LevelLoader : MonoBehaviour
{
    int brickCount;
    private void Start()
    {
        CountAllBricks();
    }
    public void DeductBrick()
    {
        brickCount--;
        GetComponent<AudioSource>().Play();
        if (brickCount <= 0)
        {
            LoadNextLevel();
        }
    }
    private void CountAllBricks()
    {
        Brick[] allBricksInLevel = FindObjectsOfType<Brick>();
        brickCount = allBricksInLevel.Length;
    }

    private void LoadNextLevel()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex + 1);
    }
}
