
using UnityEngine;

public class spawnManager : MonoBehaviour
{
    public GameObject obstacleObject;
    private Vector3 spawnPos = new  Vector3(20,0,0);
    private float startDelay = 2f;
    private float repeatRate = 2f;
    private PlayerController playerControllerScript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating("SpawnObstacle",startDelay,repeatRate);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void SpawnObstacle ()
    {
        if(playerControllerScript.gameOver == false)
        {
            Instantiate(obstacleObject,spawnPos,obstacleObject.transform.rotation);
        }
    }
}
