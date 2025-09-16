using UnityEngine;

public class moveTowards : MonoBehaviour
{

    public float moveSpeed = 0;
    public float accSpeed;
    public Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb=GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
        //when working with unity physics you can alter update to be void.FixedUpdate
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            moveSpeed = accSpeed;
            Destroy(gameObject, 5);
            
        }


        rb.linearVelocity += Vector3.forward * moveSpeed * Time.deltaTime;
        //transform.position += Vector3.forward * moveSpeed * Time.deltaTime;
    }

    public void OnCollisionEnter(Collision collision)
    {
        moveSpeed = 0;
    }

}
