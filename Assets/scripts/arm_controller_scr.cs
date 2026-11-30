using UnityEngine;
using UnityEngine.InputSystem;

public class arm_controller_scr : MonoBehaviour
{
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
 Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            Vector2 direction = (mousePos - transform.position).normalized;
            

            //  Debug.Log(mousePos);
               if(mousePos.y <= 3.75){
   transform.up = direction;
               }
        
               

    }
}
