using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float xRange = 10;
    public float speed = 10.0f;
    public float horizontalInput;
    public GameObject projectilePrefab;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");

        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);

        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        } 

        if (Input.GetKeyDown(KeyCode.Space))
        {
            //Launch the projectile from the player 

            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
        }
    }
}