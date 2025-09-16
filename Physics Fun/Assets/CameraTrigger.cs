using UnityEngine;

public class CameraTrigger : MonoBehaviour
{

    public GameManagement gameManageScript;
    public int switchToCamera;
    public int turnOffCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManageScript=GameObject.Find("Game Manager").GetComponent<GameManagement>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //public void OnTriggerEnter(Collider other)
    //{
    //    if (other.gameObject.tag == "Player")
    //    {
    //        gameManageScript.SwitchCamera(turnOffCamera,switchToCamera);
    //    }
    //}

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            gameManageScript.SwitchCamera(turnOffCamera, switchToCamera);
            print("I been hit");
        }
    }


}
