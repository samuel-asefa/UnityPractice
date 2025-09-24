using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody my_Rigidbody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(Input.GetKey("left") || Input.GetKey("right")) {
            Vector3 my_Input = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), Input.GetAxis("Forward"));
            my_Rigidbody.MovePosition(transform.position + my_Input * Time.deltaTime * 5f);
        }
    }
}
