using UnityEngine;
using UnityEngine.InputSystem;

public class PlatformerPlayer : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float acceleration = 18f;
    [SerializeField] private float jumpHeight = 2.2f;
    [SerializeField] private float gravity = -24f;
    [SerializeField] private Transform respawnPoint;

    private CharacterController controller;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    private bool won;

    public int CollectedGems { get; private set; }
    public bool HasWon => won;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (ReadRestartPressed())
        {
            Respawn();
        }

        if (won)
        {
            horizontalVelocity = Vector3.zero;
            return;
        }

        Vector2 input = ReadMoveInput();
        Vector3 desired = new Vector3(input.x, 0f, input.y) * moveSpeed;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, desired, acceleration * Time.deltaTime);

        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (ReadJumpPressed())
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        verticalVelocity += gravity * Time.deltaTime;
        Vector3 motion = horizontalVelocity + Vector3.up * verticalVelocity;
        controller.Move(motion * Time.deltaTime);

        Vector3 facing = new Vector3(horizontalVelocity.x, 0f, horizontalVelocity.z);
        if (facing.sqrMagnitude > 0.05f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(facing), 12f * Time.deltaTime);
        }

        if (transform.position.y < -12f)
        {
            Respawn();
        }
    }

    public void CollectGem()
    {
        CollectedGems++;
        PlatformerGameManager.Instance?.RefreshGemCount(CollectedGems);
    }

    public void ReachGoal()
    {
        won = true;
        PlatformerGameManager.Instance?.ShowWin(CollectedGems);
    }

    public void Respawn()
    {
        won = false;
        horizontalVelocity = Vector3.zero;
        verticalVelocity = 0f;
        controller.enabled = false;
        transform.position = respawnPoint != null ? respawnPoint.position : new Vector3(0f, 1.5f, 0f);
        transform.rotation = Quaternion.identity;
        controller.enabled = true;
        PlatformerGameManager.Instance?.RefreshGemCount(CollectedGems);
    }

    private static Vector2 ReadMoveInput()
    {
        Vector2 keyboard = Vector2.zero;
        if (Keyboard.current != null)
        {
            keyboard = new Vector2(
                (Keyboard.current.dKey.isPressed ? 1f : 0f) - (Keyboard.current.aKey.isPressed ? 1f : 0f),
                (Keyboard.current.wKey.isPressed ? 1f : 0f) - (Keyboard.current.sKey.isPressed ? 1f : 0f));
        }

        if (Gamepad.current != null && Gamepad.current.leftStick.ReadValue().sqrMagnitude > keyboard.sqrMagnitude)
        {
            keyboard = Gamepad.current.leftStick.ReadValue();
        }

        return Vector2.ClampMagnitude(keyboard, 1f);
    }

    private static bool ReadJumpPressed()
    {
        return (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.spaceKey.isPressed)) ||
               (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
    }

    private static bool ReadRestartPressed()
    {
        return Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame;
    }
}
