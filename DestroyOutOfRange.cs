using UnityEngine;

public class DestroyOutOfRange : MonoBehaviour
{
    private float topBound = 30f;
    private float lowBound = -9f;

    private float leftBound = -30;
    private float rightBound = 30;

    private static int life = 3;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //remove when object goes out of screen view
        if (transform.position.z > topBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < lowBound)
        {
            life--;
            Debug.Log("Lives: " + life);
            Destroy(gameObject);
        }


        //remove when object goes out of screen view
        if (transform.position.x > rightBound)
        {
            life--;
            Debug.Log("Lives: " + life);
            Destroy(gameObject);
        }

        if (transform.position.x < leftBound)
        {
            life--;
            Debug.Log("Lives: " + life);
            Destroy(gameObject);
        }

        if (life == 0)
        {
            Debug.Log("Game Over!");
        }
    }
}
