using UnityEngine;

public class LowFuel : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    private bool landed = false;

    private CanvasGroup canvasGroup;

    private void Start(){
        Lander.Instance.OnLanded += Lander_Onlanded;
    }

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
    }

    private void Update()
    {
        // Sine wave: starts at 0, rises smoothly to 1, falls back to 0, and repeats
        if (landed) return;
        if (Lander.Instance.getfuel()<3){
            canvasGroup.alpha = 1f;
            canvasGroup.alpha = (Mathf.Sin(Time.unscaledTime * speed - Mathf.PI / 2f) + 1f) * 0.5f;
        }
        else
        {
            canvasGroup.alpha = 0f;
        }
    }
    private void  Lander_Onlanded(object sender, Lander.OnLandedEventArgs e){
        landed = true;
        canvasGroup.alpha = 0f;
    }

}
