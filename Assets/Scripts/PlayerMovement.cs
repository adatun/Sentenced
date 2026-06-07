using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public CharacterController controller;

    [Header("Hareket Ayarları")]
    public float speed = 12f;
    public float gravity = -35f; 
    public float jumpHeight = 3f;

    [Header("Yer Kontrolü")]
    public Transform groundCheck;
    public float groundDistance = 0.2f; 
    public LayerMask groundMask;

    Vector3 velocity;
    bool isGrounded;

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

       
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }

        
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        
        
        controller.Move(move * speed * Time.deltaTime);

        
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        
        float currentGravity = gravity;
        if (velocity.y < 0) currentGravity *= 1.5f; 

        velocity.y += currentGravity * Time.deltaTime;
        
        controller.Move(velocity * Time.deltaTime);
    }
}