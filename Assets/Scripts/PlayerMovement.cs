using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 4f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    private Vector2 movement;
    private Vector2 joystickInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>(true);
        sr = GetComponentInChildren<SpriteRenderer>(true);
    }

    void Update()
    {
        float x = 0f;
        float y = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            y = 1f;
        else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            y = -1f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            x = -1f;
        else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            x = 1f;

        Vector2 keyboardInput = new Vector2(x, y);

        movement = joystickInput.sqrMagnitude > 0.01f ? joystickInput : keyboardInput;
        movement = movement.normalized;

        UpdateAnimation(movement);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    void UpdateAnimation(Vector2 dir)
    {
        if (animator != null)
        {
            animator.SetFloat("MoveX", dir.x);
            animator.SetFloat("MoveY", dir.y);
            animator.SetFloat("Speed", dir.sqrMagnitude);
        }

        if (sr != null)
        {
            if (dir.x > 0) sr.flipX = false;
            else if (dir.x < 0) sr.flipX = true;
        }
    }

    public void SetJoystickInput(Vector2 input)
    {
        joystickInput = input;
        Debug.Log("Joystick Input Set: " + input);
    }
}