using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Brick : MonoBehaviour
{
    [SerializeField] GameObject ballPrefab;
    [SerializeField]
    int health = 1;

    // Start is called before the first frame update
    void Start()
    {
        gameObject.GetComponent<SpriteRenderer>().color = Color.green;
    }

    private void OnCollisionEnter2D(Collision2D collider)
    {
        FindObjectOfType<LevelController>().IncreaseScore();
        DecreaseHealth();
    }

    private void DecreaseHealth()
    {
        health--;
        if(health <= 0)
        {
            FindObjectOfType<LevelLoader>().DeductBrick();
            Destroy(gameObject);
        }
        else
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.red;
        }
        if(Random.value > 0.9)
        { 
            Instantiate(ballPrefab);
        }
    }
}
