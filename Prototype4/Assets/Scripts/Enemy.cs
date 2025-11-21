using UnityEngine;
using UnityEngine.UIElements;

public class Enemy : MonoBehaviour
{
    public float speed;
    private Rigidbody enemyRb;
    private GameObject Player; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {  
        enemyRb = GetComponent<Rigidbody>();
        Player = GameObject.Find("Player"); 

        
    }

    // Update is called once per frame
    void Update()
    { Vector3 lookDirection = (Player.transform.position - transform.position.normalized);
        enemyRb.AddForce((lookDirection * speed)); 
    }

}

