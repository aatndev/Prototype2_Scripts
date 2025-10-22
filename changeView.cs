using UnityEngine;

public class changeView : MonoBehaviour
{
    private MeshRenderer meshRend;
    public Material[] avMaterial;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        meshRend = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {

        //Change ground view
        
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            meshRend.material = avMaterial[0];
            Debug.Log("Working");
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            meshRend.material = avMaterial[1];     
            Debug.Log("Working");       
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            meshRend.material = avMaterial[2];    
            Debug.Log("Working");        
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            meshRend.material = avMaterial[3];
            Debug.Log("Working");
        }
        
        
    }
}
