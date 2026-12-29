using UnityEngine;

public class WindArea : MonoBehaviour
{
    [SerializeField] private float force = 5f;
    [SerializeField] private float dirnL = 1f;
    [SerializeField] private float dirnU = 0f;

    private void OnTriggerStay2D(Collider2D lander){

        Rigidbody2D rb = lander.attachedRigidbody;
        if (rb != null){
            rb.AddForce(Vector2.left * force*dirnL);
            rb.AddForce(Vector2.up * force*dirnU);
        }
    }
}
