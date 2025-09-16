using UnityEngine;

public class mainFollow : MonoBehaviour
{

    public GameObject mainCamera;
    public float moveSpeed;
    public GameObject target;
    public GameObject fakeTarget;
    public float idealPosition;

    //pesudo code
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        //idealPosition = target.transform.position.x - 20;
        transform.position = Vector3.Lerp(transform.position, fakeTarget.transform.position, moveSpeed);
        transform.LookAt(target.transform);
        print(transform.position);
    }
}
