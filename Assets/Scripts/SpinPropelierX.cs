using UnityEngine;

public class RotatePropelier : MonoBehaviour
{
    public float speed = 25;
    private Vector3 offset = new Vector3(0, 0, 1000);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(offset * Time.deltaTime * speed);
    }
}
