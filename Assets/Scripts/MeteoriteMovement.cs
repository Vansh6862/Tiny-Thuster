using UnityEngine;

public class MeteoriteMovement : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float speed = 20f;
    [SerializeField] private PolygonCollider2D myPolygon;
    [SerializeField] private Collider2D targetToIgnore;
    [SerializeField] private CircleCollider2D targetToIgnore_2;


    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start(){
        if (myPolygon != null && targetToIgnore != null)
        {
            Physics2D.IgnoreCollision(myPolygon, targetToIgnore, true);
        }

        if (myPolygon != null && targetToIgnore_2 != null)
        {
            Physics2D.IgnoreCollision(myPolygon, targetToIgnore_2, true);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("CannonShots"))
        {
            Physics2D.IgnoreCollision(myPolygon, collision.collider, true);
        }
    }

    private Vector2 GetTargetPosition()
    {
        Vector2 a = pointA.position;
        Vector2 b = pointB.position;

        float distance = Vector2.Distance(a, b);
        // Mathf.Repeat goes 0 -> 1, then wraps back to 0 (no reverse)
        float t = Mathf.Repeat(Time.time * speed / distance, 1f);

        return Vector2.Lerp(a, b, t);
    }

    private void Update()
    {
        if (rb == null)
        {
            Vector2 p = GetTargetPosition();
            transform.position = new Vector3(p.x, p.y, transform.position.z);
        }
    }

    private void FixedUpdate()
    {
        if (rb != null)
            rb.MovePosition(GetTargetPosition());
    }
}
