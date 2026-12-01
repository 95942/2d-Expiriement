using UnityEngine;
using UnityEngine.InputSystem;
public class movement_script : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
    if (Input.GetKey(KeyCode.A)) rb.AddForce(Vector3.left);
    if (Input.GetKey(KeyCode.D)) rb.AddForce(Vector3.right);
    if (Input.GetKey(KeyCode.W)) rb.AddForce(Vector3.up);
    if (Input.GetKey(KeyCode.S)) rb.AddForce(Vector3.down);

    }
}
