using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(delayStart());
    }
    private void Update()
    {
        if (Input.GetKeyDown("space"))
        {
            GetComponent<Rigidbody2D>().velocity = new Vector2(5f, 5f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Zapper")
        {
            FindObjectOfType<LevelController>().DecreaseLives();
            Destroy(gameObject);
        }
    }

    IEnumerator delayStart()
    {
        yield return new WaitForSeconds(2f);
        gameObject.GetComponent<Rigidbody2D>().AddForce(new Vector3(250f, 250f, 0f));
    }
}
