using UnityEngine;

public class Cannon : MonoBehaviour
{
    [SerializeField] private Transform cannonPivot;
    [SerializeField] private GameObject CannonShot;
    [SerializeField] private float rotationSpeed = 360f;   
    [SerializeField] private float angleOffset = 0f;
    [SerializeField] private float fireInterval = 2f;

    private Transform target;
    private float timer;

    private void OnTriggerEnter2D(Collider2D lander)
    {
        target = lander.transform;
        timer = 0f;
    }

    private void OnTriggerExit2D(Collider2D lander)
    {
        target = null;
    }

    private void Update()
    {
        if (target == null) return;
        timer += Time.deltaTime;

        if (timer >= fireInterval)
        {
            timer -= fireInterval;
            Instantiate(CannonShot, cannonPivot.position, cannonPivot.rotation);
        }

        Vector2 dir = target.position - cannonPivot.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + angleOffset;

        Quaternion targetRot = Quaternion.Euler(0f, 0f, angle);
        cannonPivot.rotation = Quaternion.RotateTowards(
            cannonPivot.rotation, targetRot, rotationSpeed * Time.deltaTime);
    }
}
