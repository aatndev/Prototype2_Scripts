using Unity.VisualScripting; //in animals
using UnityEngine;
using UnityEngine.UI;

public class DestroyCollision : MonoBehaviour
{
    private static int score = 0;
    private int fed = 0;
    public int health = 2;
    public Slider healthSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        healthSlider.minValue = 0;
        healthSlider.maxValue = health;
        healthSlider.value = 0;
    }

    // Update is called once per frame
    void Update()
    {

    }
    void OnTriggerEnter(Collider other)
    {
        fed++;
        healthSlider.value = fed;
        if (fed == health)
        {
            score += 10;
            Destroy(gameObject);
            Debug.Log("score: " + score);
        }
        Destroy(other.gameObject);
    }
}
