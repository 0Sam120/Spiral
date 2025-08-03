using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;
using System.Collections;

public class Controller : MonoBehaviour
{
    [SerializeField] CinemachineCamera cam;
    [SerializeField] CharacterController controller;
    [SerializeField] Gun gun;

    
    public Vector2 moveInput;
    public Vector2 lookInput;
    public bool shootInput;

    public Vector2 lookSensitivity = new Vector2(0.1f, 0.1f);
    public Vector3 currentVelocity { get; private set; }


    public float maxSpeed = 3.5f;
    public float acceleration = 15f;
    public float pitchLimit = 85f;
    public float currentPitch = 0f;
    public float jumpHeight = 2f;
    public float gravityScale = 3f;
    public float verticalVelocity = 0f;

    
    public float CurrentSpeed { get; private set; }

    public float CurrentPitch
    {
        get => currentPitch;

        set
        {
            currentPitch = Mathf.Clamp(value, -pitchLimit, pitchLimit);
        }
    }

    public bool isGrounded => controller.isGrounded;

    private void OnValidate()
    {
        if (controller == null) controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        MoveUpdate();
        LookUpdate();
    }

    private void MoveUpdate()
    {
        Vector3 motion = transform.forward * moveInput.y + transform.right * moveInput.x;
        motion.y = 0f;
        motion.Normalize();

        if(motion.sqrMagnitude >= 0.01f)
        {
            currentVelocity = Vector3.MoveTowards(currentVelocity, motion * maxSpeed, acceleration * Time.deltaTime);
        }
        else
        {
            currentVelocity = Vector3.MoveTowards(currentVelocity, Vector3.zero, acceleration * Time.deltaTime);
        }

        if(isGrounded && verticalVelocity <= 0.01f)
        {
            verticalVelocity = -3f;
        }
        else
        {
            verticalVelocity += Physics.gravity.y * gravityScale * Time.deltaTime;
        }

        Vector3 fullVelocity = new Vector3(currentVelocity.x, verticalVelocity, currentVelocity.z);

        controller.Move(fullVelocity * Time.deltaTime);

        CurrentSpeed = currentVelocity.magnitude;

    }

    void LookUpdate()
    {
        Vector2 input = new Vector2(lookInput.x * lookSensitivity.x, lookInput.y * lookSensitivity.y);
        CurrentPitch -= input.y;
        cam.transform.localRotation = Quaternion.Euler(CurrentPitch, 0f, 0f);
        transform.Rotate(Vector3.up * input.x);
    }

    public void TryJump()
    {
        if (!isGrounded) return;

        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * Physics.gravity.y * gravityScale);
    }

    public void HandleShootInput(bool isPressed)
    {
        if (gun == null) return;

        if (gun.automatic)
        {
            if (isPressed)
                StartCoroutine(AutoFire());
            else
                StopCoroutine(AutoFire());
        }
        else
        {
            if (isPressed)
                gun.TryShoot();
        }
    }

    private IEnumerator AutoFire()
    {
        while (true)
        {
            gun.TryShoot();
            yield return new WaitForSeconds(gun.fireCooldown);
        }
    }
}
