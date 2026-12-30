using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float turnSpeed = 120f;

    public float moveSpeed = 2f;
    private CharacterController controller;
   
       void Start()
    {   
        controller = GetComponent<CharacterController>();
        // Cursor.lockState = CursorLockMode.Locked;
        // Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        
        if(Keyboard.current == null)
        {
            return;
        }
        float turn = 0f;
        if(Keyboard.current.aKey.isPressed)
        {
            turn -= 1;
        }
        if(Keyboard.current.dKey.isPressed) 
        {
            turn += 1;
        }
        transform.Rotate(0f,turn * turnSpeed * Time.deltaTime, 0f);
        float moveDir = 0f;
        if (Keyboard.current.wKey.isPressed)
        {
            moveDir += 1;
        }
        if (Keyboard.current.sKey.isPressed)
        {
            moveDir -= 1;
        }
        controller.Move(transform.forward * moveDir *moveSpeed * Time.deltaTime );
    }
}
