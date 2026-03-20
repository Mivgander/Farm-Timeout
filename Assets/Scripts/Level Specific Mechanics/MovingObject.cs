using UnityEngine;

public class MovingObject : MonoBehaviour
{
    [SerializeField] private Vector2 moveDir;
    [SerializeField] private float moveSpeed;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + moveDir * moveSpeed * Time.fixedDeltaTime);
    }

    public void SetMoveSpeed(float newMoveSpeed)
    {
        moveSpeed = newMoveSpeed;
    }

    public void Disable()
    {
        gameObject.SetActive(false);
    }
}
