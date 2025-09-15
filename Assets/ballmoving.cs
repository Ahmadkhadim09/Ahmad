using UnityEngine;

public class BallMoving : MonoBehaviour
{
    public float speed = 5f; // Movement speed

    void Update()
    {
        // Get inputs
        float horizontal = Input.GetAxis("Horizontal"); // A/D or Left/Right
        float vertical = Input.GetAxis("Vertical");     // W/S or Up/Down

        // Create movement vector
        Vector3 movement = new Vector3(horizontal * speed, GetComponent<Rigidbody>().linearVelocity.y, vertical * speed);

        // Apply movement
        GetComponent<Rigidbody>().linearVelocity = movement;
    }
}
