using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    //public GameObject[] animalPrefabsLR;
    //public GameObject[] animalPrefabsRL;
    private float zRange = 20;
    private float xRange = 18;

    private float xRangeVer = 27;
    private float zTop = 15;
    private float zBottom = 2;
    private float startDelay = 1.5f;
    private float repeatDelay = 5f;
    //float xRange = 15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, repeatDelay);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnRandomAnimal()
    {
        int i, j, k;
        i = Random.Range(0, animalPrefabs.Length);
        j = Random.Range(0, animalPrefabs.Length);
        k = Random.Range(0, animalPrefabs.Length);

        //float posIndex = Random.Range(-xRange, xRange);
        //Instantiate(animalPrefabs[i], new Vector3(posIndex, 0, zRange), animalPrefabs[i].transform.rotation);

        Vector3 posIndexHor = new Vector3(Random.Range(-xRange, xRange), 0, zRange);
        Vector3 posIndexLR = new Vector3(-xRangeVer, 0, Random.Range(zTop, zBottom));
        Vector3 posIndexRL = new Vector3(xRangeVer, 0, Random.Range(zTop, zBottom));

        Instantiate(animalPrefabs[i], posIndexHor, animalPrefabs[i].transform.rotation);
        Instantiate(animalPrefabs[j], posIndexLR, Quaternion.Euler(0, 90, 0));
        Instantiate(animalPrefabs[k], posIndexRL, Quaternion.Euler(0, -90, 0));
    }
}
