using UnityEngine;

public class ballSelfDestruct : MonoBehaviour
{

    public GameObject ball;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.tag == "Cake")
        {
            Destroy(ball,5);

        }


    }
}
