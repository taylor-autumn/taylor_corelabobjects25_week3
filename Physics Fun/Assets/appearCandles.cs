using UnityEngine;

public class appearCandles : MonoBehaviour
{

    public GameObject candle1;
    public GameObject candle2;
    public GameObject candle3;  
    public GameObject candle4;  
    public GameObject candle5;
    public GameObject candle6;
    public GameObject fire;
    public GameObject initiatorCandle;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //finalCake.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.tag == "First Candle")
        {
            print("Wow it's a CAKE!");
            candle1.SetActive(true);
            candle2.SetActive(true);
            candle3.SetActive(true);
            candle4.SetActive(true);
            candle5.SetActive(true);
            candle6.SetActive(true);
            fire.SetActive(true);
            Destroy(initiatorCandle);
            
        }


    }
}
