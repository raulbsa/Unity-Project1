using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // We`ll move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * 20); // Vector3.forward é equivalente a new Vector3(0, 0, 1).

    }
}
