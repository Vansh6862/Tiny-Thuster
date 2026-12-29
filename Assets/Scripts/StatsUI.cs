using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class StatsUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statsTextMesh;
    [SerializeField] private GameObject SpeedRightArrow;
    [SerializeField] private GameObject SpeedLeftArrow;
    [SerializeField] private GameObject SpeedTopArrow;
    [SerializeField] private GameObject SpeedBottomArrow;
    [SerializeField] private Image fuelImage;


    private void Update(){
        UpdateStatsTextMesh();
    }

    private void UpdateStatsTextMesh(){
        SpeedRightArrow.SetActive(Lander.Instance.GetSpeedX() > 0);
        SpeedLeftArrow.SetActive(Lander.Instance.GetSpeedX() < 0);
        SpeedTopArrow.SetActive(Lander.Instance.GetSpeedY() > 0);
        SpeedBottomArrow.SetActive(Lander.Instance.GetSpeedY() < 0);
        statsTextMesh.text = GameManager.Instance.getscore() + "\n"+
        GameLevel.Instance.GetLevelNumber() + "\n"+
        Mathf.Round(GameManager.Instance.getTime()) + "\n"+
        Mathf.Abs(Mathf.Round(Lander.Instance.GetSpeedX() * 10f)) +"\n"+
        Mathf.Abs(Mathf.Round(Lander.Instance.GetSpeedY() * 10f)) + "\n"+
        Mathf.Round(Lander.Instance.getfuel() * 10f);
        fuelImage.fillAmount = (Lander.Instance.getfuel() / 10f);
        //Debug.Log(Lander.Instance.getfuel() / 10f);
    }
    
}
