using UnityEngine;
using UnityEngine.Subsystems;

public class GameManagement : MonoBehaviour
{
    //for array one
    public GameObject cameraObject;
    public GameObject[] cameraList;
    public appearCandles candleRef;
    //public int cameraAmount;
    // or also for array
    //public GameObject[] cameraList = new GameObject[7];
    //means this is my array and it will have this many game objects
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    //public GameObject preFabSphere;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        candleRef.candle1.SetActive(false);
        candleRef.candle2.SetActive(false);
        candleRef.candle3.SetActive(false);
        candleRef.candle4.SetActive(false);
        candleRef.candle5.SetActive(false);
        candleRef.candle6.SetActive(false);
        candleRef.fire.SetActive(false);

        //cameraList = GameObject.FindGameObjectsWithTag("MainCamera");
        //foreach (GameObject camera in cameraList)
        //{

        //    cameraAmount += 1;
        //    print(cameraAmount);
        //}
        //ExampleSubsystem of a for loop

    }
    //whenever doing loops, NEVER do it in update

    // Update is called once per frame
    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    cameraList[5].SetActive(false);
        //    cameraList[4].SetActive(true);
        //}

    }

    public void SwitchCamera(int currentCam,int switchCam)
    {
        cameraList[currentCam].GetComponent<Camera>().enabled = false;
        cameraList[switchCam].GetComponent<Camera>().enabled = true;
        print("called");


    }

    //custom methods always under void update
    //public void CreateSphere()
    //    {
    //    Instantiate(preFabSphere, new Vector3(20,40,5), Quaternion.identity);


    //    }

    //this is the same thing as a function just called a method, only does something when called
    //first parameter is what is instantiating (cloning) and second one is where we want it
    //This code above will destroy the sphere when touched (according to collision script) and then bring it back at 
    //the new vector 3 points while saying to do it at normal rotation default which is the quaternion stuff
//random location would be like random.range(input range);
}