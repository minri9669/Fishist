using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float flipSpeed = 15f;

    private Rigidbody2D rb;
    private Vector2 movement;
    private float baseScaleX;
    private float baseScaleY;
    private float baseScaleZ;
    private float targetScaleX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        baseScaleX = Mathf.Abs(transform.localScale.x);
        baseScaleY = transform.localScale.y;
        baseScaleZ = transform.localScale.z;
        targetScaleX = baseScaleX;
    }

    void Update()
    {
        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                moveX -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                moveX += 1f;

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                moveY += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                moveY -= 1f;
        }

        movement = new Vector2(moveX, moveY).normalized;

        if (moveX > 0.01f)
            targetScaleX = baseScaleX;
        else if (moveX < -0.01f)
            targetScaleX = -baseScaleX;

        float currentX = Mathf.Lerp(transform.localScale.x, targetScaleX, flipSpeed * Time.deltaTime);
        transform.localScale = new Vector3(currentX, baseScaleY, baseScaleZ);
    }

    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}
