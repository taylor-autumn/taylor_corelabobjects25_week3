using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    
    public GameObject player;
    public Vector3 spawnPosition;
    public Vector3 currentPos;
    
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        currentPos = player.transform.position; 

        if (currentPos.y <= -10) 
        {
           transform.position = spawnPosition;
        }
    }
}
