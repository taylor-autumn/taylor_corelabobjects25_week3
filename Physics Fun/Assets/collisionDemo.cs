using UnityEngine;

public class collisionDemo : MonoBehaviour
{
    public GameObject glassPiece;
    public GameObject button;
    //public GameManagement gameManageScript;

    //public GameObject followPlayer; for camera when the main player thing is setup

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {


    }

    //if on trigger, called when collided with other objet from trigger, use this if trigger button is checked on this object
    // one equal sign is to assign, two equal signs is to compare
    public void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.tag == "Player")
        {
            print("I have been hit! D:");
            Vector3 buttonDownPos = button.transform.position;
            buttonDownPos.y = -.85f;
            button.transform.position = buttonDownPos;
            print(button.transform.position.y);
            Destroy(glassPiece, .5f);
        }
        

    }
    //if u want to make something dissapear, still can access it if needed, it just toggles the deactivation, can be turned back on
    //gameObject.setActive(false);

    //if u want to destroy something
    //destroy(gameObject)
    //you can also put two parameters into it like Destroy(GameObject,#) #= how many seconds it will wait before destroying, no delta time needed
    //destroy something like a bullet that is no longer needed after used


        // if on collision
    //public void OnCollisionEnter(Collision collision)
    //{
        
    //}
}




