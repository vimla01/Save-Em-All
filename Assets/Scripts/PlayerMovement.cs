using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public float moveDistance = 1f;
    public float moveSpeed = 4f;

    private bool isMoving = false;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>(true);
        sr = GetComponentInChildren<SpriteRenderer>(true);
    }

    // ⭐ KEYBOARD INPUT
    void Update()
{
    if (isMoving) return;

    // TAP movement
    if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        MoveUp();

    else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        MoveDown();

    else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        MoveLeft();

    else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        MoveRight();


    // HOLD movement
    else if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        MoveUp();

    else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        MoveDown();

    else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        MoveLeft();

    else if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        MoveRight();
}

    IEnumerator Move(Vector2 direction)
    {
        if (isMoving) yield break;

        isMoving = true;

        Vector2 startPos = rb.position;
        Vector2 targetPos = startPos + direction * moveDistance;

        UpdateAnimation(direction);

        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime * moveSpeed;
            rb.MovePosition(Vector2.Lerp(startPos, targetPos, t));
            yield return null;
        }

        rb.MovePosition(targetPos);

        if (animator != null)
            animator.SetFloat("Speed", 0);

        isMoving = false;
    }

    void UpdateAnimation(Vector2 dir)
    {
        if (animator != null)
        {
            animator.SetFloat("MoveX", dir.x);
            animator.SetFloat("MoveY", dir.y);
            animator.SetFloat("Speed", 1);
        }

        if (sr != null)
        {
            if (dir.x > 0) sr.flipX = false;
            if (dir.x < 0) sr.flipX = true;
        }
    }

    public void MoveUp() { StartCoroutine(Move(Vector2.up)); }
    public void MoveDown() { StartCoroutine(Move(Vector2.down)); }
    public void MoveLeft() { StartCoroutine(Move(Vector2.left)); }
    public void MoveRight() { StartCoroutine(Move(Vector2.right)); }
}