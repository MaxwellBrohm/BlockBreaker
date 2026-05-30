using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Paddle : MonoBehaviour
{
    [SerializeField] 
    int Speed;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.position = new Vector2(0f, -4.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKey("left")  && transform.position.x > -5.5)
        {
            gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(-10f*Speed, 0f);
        }
        else if(Input.GetKey("right") && transform.position.x < 5.5)
        {
            gameObject.GetComponent<Rigidbody2D>().velocity = new Vector2(10f*Speed, 0f);
        }
        else
        {
            gameObject.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
        }
    }
}
