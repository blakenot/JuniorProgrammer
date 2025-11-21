using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float horizontalInput;
    public float forwardInput;
    [SerializeField] private float speed = 30.0f;
    [SerializeField] private float turnSpeed = 5.0f;
    public GameObject[] wheels;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Move the vehicle forward 
        //transform.Translate(0, 0, 1);
        //transform.Translate(Vector3.forward); // vector3.forwars does the same as the 0,0,1 
        // Issue the speed is out of control  becauset he update is called once per frame and in 60fps  
        // it is called 60 times i.e 60 units movement per second  we need to control that  

        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical"); 
        //moves the car forward 
        transform.Translate(Vector3.forward * Time.deltaTime * speed*forwardInput);
        // Moves the car based on horizontal input       
        transform.Rotate(Vector3.up*Time.deltaTime * turnSpeed*horizontalInput);


        float wheelRotationSpeed = speed * forwardInput * Time.deltaTime * 360f; // 360 for full rotation per unit
        foreach (GameObject wheel in wheels)
        {
            wheel.transform.Rotate(Vector3.right * wheelRotationSpeed);
        }

    }
}
