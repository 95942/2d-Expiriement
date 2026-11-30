using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
   // float horizontalinput = Input.GetAxis("Horizontal");
    Rigidbody2D rb;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
           //      Vector3 direction = new Vector3(horizontalinput, 0);
         if (Input.GetKeyDown("d"))
        {
            Debug.Log("pressed d");
   //     transform.Translate(direction * 10 * Time.deltaTime);
        //   rb.AddForce(new Vector2(Time.deltaTime * 20, 0), ForceMode2D.Force);
        } 
    }
}
