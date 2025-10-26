using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private float speed = 30.0f;
    private float turnSpeed = 45.0f;
    private float horizontalInput;
    private float forwardInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // This is where we get player input
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");

        // We move the vehicle forward
        // O valor de Time.deltaTime em Unity representa o tempo (em segundos) que passou desde o último frame.
        // Ele é usado para garantir que movimentos e animações sejam independentes da taxa de quadros (frame rate).
        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput); // Vector3.forward é equivalente a new Vector3(0, 0, 1).
        // We turn the vehicle
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horizontalInput);
    }
}
