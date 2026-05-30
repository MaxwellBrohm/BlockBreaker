using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelController : MonoBehaviour
{
    int score = 0;
    [SerializeField] int lives = 3;
    [SerializeField] Text scoreText;
    [SerializeField] Text livesText;
    [SerializeField] GameObject ballPrefab;
    private void Awake()
    {
        LevelController[] objs = FindObjectsOfType<LevelController>();
        if (objs.Length > 1)
        {
            Destroy(gameObject);
        }
        DontDestroyOnLoad(gameObject);
    }
    public void StartGame()
    {
        SceneManager.LoadScene("Block Breaker");
    }
    public void RestartGame()
    {
        SceneManager.LoadScene("Block Breaker");
    }
    public void DecreaseLives()
    {
        lives--;
        livesText.text = lives.ToString();
        if (lives > 0)
        {
            ReSpawnPlayer();
        }
        else
        {
            SceneManager.LoadScene("End Screen");
        }
    }
    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
    public void ReSpawnPlayer()
    {
        Vector3 respawnPosition = new Vector3(0, -4, 0);

        Instantiate(ballPrefab, respawnPosition, Quaternion.identity);
    }
    public void ResetGame()
    {
        score = 0;
        scoreText.text = score.ToString();
        lives = 3;
        livesText.text = lives.ToString();
    }
}   


