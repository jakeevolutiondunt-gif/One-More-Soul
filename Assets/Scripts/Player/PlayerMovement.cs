using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;

    [Header("Roll")]
    [SerializeField] private float rollDistance = 4f;
    [SerializeField] private float rollDuration = 0.3f;
    [SerializeField] private float rollCooldown = 2f;

    private CharacterController controller;

    private Vector3 movement;
    private Vector3 rollDirection;

    private bool isRolling;
    private float rollTimer;
    private float cooldownTimer;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        if (isRolling)
        {
            UpdateRoll();
            return;
        }

        ReadMovement();

        if (Keyboard.current.spaceKey.wasPressedThisFrame &&
            cooldownTimer <= 0f)
        {
            StartRoll();
            return;
        }

        controller.SimpleMove(movement * moveSpeed);
    }

    private void ReadMovement()
    {
        movement = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
            movement.z += 1;

        if (Keyboard.current.sKey.isPressed)
            movement.z -= 1;

        if (Keyboard.current.aKey.isPressed)
            movement.x -= 1;

        if (Keyboard.current.dKey.isPressed)
            movement.x += 1;

        movement = movement.normalized;

        if (movement != Vector3.zero)
            transform.forward = movement;
    }

    private void StartRoll()
    {
        if (movement == Vector3.zero)
            rollDirection = transform.forward;
        else
            rollDirection = movement;

        isRolling = true;
        rollTimer = rollDuration;
        cooldownTimer = rollCooldown;
    }

    private void UpdateRoll()
    {
        float rollSpeed = rollDistance / rollDuration;

        controller.Move(rollDirection * rollSpeed * Time.deltaTime);

        rollTimer -= Time.deltaTime;

        if (rollTimer <= 0f)
            isRolling = false;
    }

    public void ApplyRollUpgrade(float distanceBonus, float cooldownReduction)
    {
        rollDistance += distanceBonus;
        rollCooldown = Mathf.Max(0.2f, rollCooldown - cooldownReduction);
    }
}