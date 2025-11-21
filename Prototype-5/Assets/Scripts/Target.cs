using TMPro;
using UnityEngine;
using UnityEngine.VFX;

public class Target : MonoBehaviour
{
    public TextMeshProUGUI gameOverText;
    private Rigidbody targetRb;
    private float minSpeed = 12;
    private float maxSpeed = 16;
    public int pointValue;
    private float maxTorque = 10;
    private float xRange = 4;
    private float ySpawnPos = -6;
    private GameManager gameManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        targetRb.AddForce(RandomForce(), ForceMode.Impulse); 
        targetRb.AddTorque(RandomTorque(),RandomTorque(),RandomTorque(),ForceMode.Impulse);
        transform.position = RandomSpawnPos(); 

        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
    } 

    
    Vector3 RandomForce()
    {
        return Vector3.up * Random.Range(minSpeed, maxSpeed); 
    } 

    float RandomTorque()
    {
        return Random.Range(-maxTorque, maxTorque); 
    } 

    Vector3 RandomSpawnPos()
    {
        return new Vector3(Random.Range(-xRange, xRange), ySpawnPos);
    }
    private void OnMouseDown()
    {
        Debug.Log("Target clicked!");
        Destroy(gameObject);
        gameManager.UpdateScore(pointValue);
    }



    public void GameOver()
    {
        gameOverText.gameObject.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
        if (!gameObject.CompareTag("Bad")) 
        { GameOver(); 
        }
    }



        // Update is called once per frame
        void Update()
    {
        
    }
}
