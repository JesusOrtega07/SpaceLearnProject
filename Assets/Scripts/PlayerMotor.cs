using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMotor : MonoBehaviour
{

    private CharacterController controller;
    private Vector3 playerVelocity;
    private bool isGrounded;
    public float gravity = -9.81f;
    public float speed = 5.0f;

    public float jumpHeight = 1.0f;

    // Start is called before the first frame update
    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded = controller.isGrounded;
    }

    public void ProcessMove(Vector2 input)
{
    Vector3 moveDirection = Vector3.zero;
    moveDirection.x = input.x;
    moveDirection.z = input.y;

    // ADD THIS LINE: This converts world direction to local direction
    Vector3 relativeMove = transform.TransformDirection(moveDirection);

    // Update the Move call to use relativeMove instead of moveDirection
    controller.Move(relativeMove * speed * Time.deltaTime);

    // Gravity logic stays the same
    playerVelocity.y += gravity * Time.deltaTime;
    if (isGrounded && playerVelocity.y < 0)
    {
        playerVelocity.y = -2f;
    }
    controller.Move(playerVelocity * Time.deltaTime);
}

    public void Jump()
    {
        if (isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jumpHeight * -1.0f * gravity);
        }
    }
}
