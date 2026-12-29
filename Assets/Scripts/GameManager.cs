using UnityEngine;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;


public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get;private set; }

    [SerializeField] private Lander lander;
    private static int levelNumber=1;
    [SerializeField] private List<GameLevel> gameLevelList;
    [SerializeField] private CinemachineCamera cinemachineCamera;
    private int score;
    private float time;
    private bool isTimerActive;

    public void AddScore(int CoinAmount){
        score += CoinAmount;
    }

    private void Update(){
        if (isTimerActive){
            time += Time.deltaTime;
        }
    }

    private void Start(){
        Lander.Instance.OnStateChange += Lander_OnStateChange;
        LoadCurrentLevel();
    }

    private void Lander_OnStateChange(object sender,Lander.OnStateChangeEventArgs e){
        isTimerActive = e.state == Lander.State.Normal;
        if (e.state == Lander.State.Normal){
            cinemachineCamera.Target.TrackingTarget = Lander.Instance.transform;
            CinemachineCameraZoom2D.Instance.SetNormalOrthographicSize();

        }
    }


    private void LoadCurrentLevel(){
        foreach (GameLevel gameLevel in gameLevelList)
        {
            if (gameLevel.GetLevelNumber() == levelNumber){
                GameLevel spawnedGameLevel = Instantiate(gameLevel,Vector3.zero,Quaternion.identity);
                Lander.Instance.transform.position = spawnedGameLevel.GetLanderStartPosition();
                cinemachineCamera.Target.TrackingTarget = spawnedGameLevel.GetCameraStartTargetTransform();
                CinemachineCameraZoom2D.Instance.SetTargetOrthographicSize(spawnedGameLevel.GetZoomedOutOrthographicSize());
            }
        }
    }

    private void Awake(){
        Instance = this;
        lander.AddScore += Lander_AddScore;
    }
    private void Lander_AddScore(object sender, System.EventArgs e){
        AddScore(500);
        Debug.Log(score);
    }

    public int getscore(){
        return score;
    }

    public float getTime(){
        return time;
    }

    public void GoToNextLevel(){
        levelNumber++;
        SceneLoader.LoadScene(SceneLoader.Scene.GameScene);
    }

    public void RetryThisLevel(){
        SceneLoader.LoadScene(SceneLoader.Scene.GameScene);

    }


}
