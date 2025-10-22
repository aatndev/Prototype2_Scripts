using Unity.VisualScripting.Dependencies.NCalc;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour
{
    private float speed = 20.0f;
    private float horIn;
    private float verIn;
    private float topBound = 19.1f;
    private float lowBound = -4.2f;
    private float xRange = 21.0f;

    public GameObject[] foods;
    public GameObject food;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horIn = Input.GetAxis("Horizontal");
        verIn = Input.GetAxis("Vertical");

        transform.Translate(Vector3.right * horIn * speed * Time.deltaTime);
        transform.Translate(Vector3.forward * verIn * speed * Time.deltaTime);

        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        if (transform.position.z > topBound)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, topBound);
        }
        if (transform.position.z < lowBound)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, lowBound);
        }
        //can be used to check if the plane went thorugh green path

        if (Input.GetKeyDown(KeyCode.Space))
        {
            //Instantiate() - create an object or create a copy of an object
            Instantiate(food, transform.position, food.transform.rotation);
        }

        if(Input.GetKeyDown(KeyCode.Alpha5))
        {
            food = foods[1];
        }
        if(Input.GetKeyDown(KeyCode.Alpha6))
        {
            food = foods[2];
        }
        if(Input.GetKeyDown(KeyCode.Alpha7))
        {
            food = foods[0];
        }
    }
}
