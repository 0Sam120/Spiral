using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Controller))]
public class InputManager : MonoBehaviour
{
    [SerializeField] Controller controller;

    private void OnValidate()
    {
        if (controller == null) controller = GetComponent<Controller>();
    }

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnMove(InputValue value)
    {
        controller.moveInput = value.Get<Vector2>();
    }

    private void OnLook(InputValue value)
    {
        controller.lookInput = value.Get<Vector2>();
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            controller.TryJump();
        }
    }

    private void OnAttack(InputValue value)
    {
        if (value.isPressed)
        {
            Debug.Log("Shots fired");
            controller.HandleShootInput(value.isPressed);
        }
    }

    
}
