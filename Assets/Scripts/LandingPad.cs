using UnityEngine;

public class LandingPad : MonoBehaviour
{
    // currently i am not doing anything with scoremultiplier
    [SerializeField] private int scoreMultiplier;

    public int GetScoreMultiplier(){
        return scoreMultiplier;
    }
}
