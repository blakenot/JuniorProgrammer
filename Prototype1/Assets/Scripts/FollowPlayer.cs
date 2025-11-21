using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    private Vector3 offset;
    

    void Start()
    {
        // Calculate offset based on desired camera position and player's initial position
        offset = new Vector3(-2.54f, 7.36f, 360.22f) - player.transform.position;
    }

    void LateUpdate()
    {
        // Maintain the calculated offset
        transform.position = player.transform.position + offset;
    }
}
