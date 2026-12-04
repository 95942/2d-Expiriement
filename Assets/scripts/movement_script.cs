using UnityEngine;
using UnityEngine.InputSystem;
public class movement_script : MonoBehaviour
{
    public float jumpSpeed = 0.1f;
    private bool allowedtojump = true;
    private float jumptimer = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       transform.rotation = Quaternion.Euler(0, 0, 0);
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
    if (Input.GetKey(KeyCode.A)) rb.AddForce(Vector2.left);
    if (Input.GetKey(KeyCode.D)) rb.AddForce(Vector2.right);
     
    

    if (Input.GetKey(KeyCode.W)){
        if(allowedtojump == true && jumptimer < 50){ 
            jumptimer++;
   rb.AddForce(Vector2.up * jumpSpeed, ForceMode2D.Impulse);


        }
    }
    }
  void OnCollisionEnter2D(Collision2D collision)
    {
        
jumptimer = 0f;
    }
}
