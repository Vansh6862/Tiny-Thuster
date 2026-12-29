using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class LandingUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI titleTextMesh;
    [SerializeField] private TextMeshProUGUI statsTextMesh;
    [SerializeField] private TextMeshProUGUI nextButtonTextMesh;
    [SerializeField] private Button nextButton;
    private Action nextButtonClickAction;

    private void  Start(){
        Lander.Instance.OnLanded += Lander_Onlanded;
        hide();
    }

    private void Awake(){
        nextButton.onClick.AddListener(() => {
            nextButtonClickAction();
        });
        if (GameInput.Instance.IsGamePadClickActionPressed()){
            Debug.Log("Click");
                nextButtonClickAction();
            }
    }

    private void Update(){
        if (GameInput.Instance.IsGamePadClickActionPressed()){
            Debug.Log("Click");
                nextButtonClickAction();
        }
    }


    private void  Lander_Onlanded(object sender, Lander.OnLandedEventArgs e){

        if (e.landingType == Lander.LandingType.Success) {
            titleTextMesh.text = "Success Landing";
            nextButtonTextMesh.text = "Continue";
            nextButtonClickAction = GameManager.Instance.GoToNextLevel;
        } else {
            titleTextMesh.text = "<color=#ff0000>Crash!</color>";
            nextButtonTextMesh.text = "Retry";
            nextButtonClickAction = GameManager.Instance.RetryThisLevel;
        }

        statsTextMesh.text = Mathf.Round(e.landingSpeed * 10f) + "\n"+
            Mathf.Round(e.dotVector *10f) + "\n"+
            e.score;

        show();
    }

    private void show(){
        gameObject.SetActive(true);
    }

    private void hide(){
        gameObject.SetActive(false);
    }

}
