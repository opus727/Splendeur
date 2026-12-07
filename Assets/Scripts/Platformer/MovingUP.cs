using UnityEngine;

public class MovingPlatformUP : MonoBehaviour
{
    public float moveDistanceUP = 3f; // How far to move from the start position
    public float speedUP = 2f;        // Platform speed
    public bool cycleUP = false;      // If true, loops instead of ping-pong

    private Vector3 startPosUP;
    private Vector3 targetPosUP;
    private bool movingUp = true;

    void Start()
    {
        startPosUP = transform.position;
        targetPosUP = startPosUP + Vector3.up * moveDistanceUP;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        // Set as kinematic using the new API
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void FixedUpdate()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosUP, speedUP * Time.deltaTime);

        // When the platform reaches its target, reverse or reset
        if (Vector3.Distance(transform.position, targetPosUP) < 0.01f)
        {
            if (cycleUP)
            {
                // Instantly reset to the other side
                transform.position = startPosUP;
            }
            else
            {
                // Ping-pong movement
                movingUp = !movingUp;
                targetPosUP = movingUp ? startPosUP + Vector3.up * moveDistanceUP : startPosUP - Vector3.up * moveDistanceUP;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
