using UnityEngine;
using UnityEngine.InputSystem;

public class player_mover_scr : MonoBehaviour
{
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
       if (Input.GetKey(KeyCode.A)) rb.AddForce(Vector3.left);
        
               

    }
}
