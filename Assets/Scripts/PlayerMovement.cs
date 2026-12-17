using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public float spinSpeed = 10000f;
    public float turnSpeed = 12f;

    public Transform cameraTransform;
    
    private Rigidbody rb;
    private Vector2 moveInput;
    private bool isGrounded = true;
    private bool isSpinning = false;

    public float spinDuration = 0.6f;
    private Coroutine spinCoroutine;

    public bool IsSpinning => isSpinning; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        if(cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(cameraTransform == null)
        {
            return;
        }
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 movement = forward * moveInput.y + right * moveInput.x;

        // Move player
        rb.MovePosition(
            rb.position + movement * moveSpeed * Time.fixedDeltaTime
        );

        // Rotate player toward movement direction
        if (movement.sqrMagnitude > 0.01f && !isSpinning)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);

            rb.MoveRotation(
                Quaternion.Slerp(
                    rb.rotation,
                    targetRotation,
                    turnSpeed * Time.fixedDeltaTime
                )
            );
        }

        // Spin 
        if (isSpinning)
        {
            rb.MoveRotation(
                rb.rotation * Quaternion.Euler(
                    0f,
                    spinSpeed * Time.fixedDeltaTime,
                    0f
                )
            );
        }
    }
    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    public void Jump(InputAction.CallbackContext context)
    {
        if(context.performed && isGrounded)
        {
            rb.linearVelocity = new Vector3(
                rb.linearVelocity.x,
                jumpForce,
                rb.linearVelocity.z
            );
            isGrounded = false;
        }
    }
    public void OnCollisionEnter(Collision collision){
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    public void Spin(InputAction.CallbackContext context)
    {
        if (context.performed && !isSpinning)
        {
            spinCoroutine = StartCoroutine(SpinAttack());
        }
        //transform.Rotate(0f, spinSpeed, 0f);
    }
    private IEnumerator SpinAttack()
    {
        isSpinning = true;
        yield return new WaitForSeconds(spinDuration);

        isSpinning = false;
        spinCoroutine = null;
    }
}
