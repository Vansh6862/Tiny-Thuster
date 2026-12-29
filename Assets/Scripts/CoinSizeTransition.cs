using UnityEngine;

public class CoinSizeTransition : MonoBehaviour
{
    [SerializeField] private float speed =2.5f;

    private Vector3 baseScale;

    private void Awake()
    {
        baseScale = transform.localScale;
    }

    private void Update()
    {
        float t = (Mathf.Sin(Time.unscaledTime * speed - Mathf.PI / 2f) + 1f) * 0.5f;
        float scale = Mathf.Lerp(1f, 1.2f, t);

        transform.localScale = new Vector3(baseScale.x * scale, baseScale.y * scale, baseScale.z);
    }
}
