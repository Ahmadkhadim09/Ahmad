using UnityEngine;

public class HeroController : MonoBehaviour
{
    public float speed = 5f; // Movement speed

    void Update()
    {
        float h = Input.GetAxis("Horizontal"); // A/D or arrow keys
        float v = Input.GetAxis("Vertical");   // W/S or arrow keys

        Vector3 movement = new Vector3(h, 0, v) * speed * Time.deltaTime;
        transform.Translate(movement, Space.World);

        // Rotate hero to face movement direction
        if (movement != Vector3.zero)
            transform.forward = movement;
    }
}
