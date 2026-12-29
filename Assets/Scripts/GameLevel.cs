using UnityEngine;

public class GameLevel : MonoBehaviour
{

    public static GameLevel Instance { get;private set; }
    [SerializeField] private int levelNumber;
    [SerializeField] private Transform landerStartPositionTransform;
    [SerializeField] private Transform cameraStartTargetTransform;
    [SerializeField] private float zoomedOutOrthographicSize;

    private void Awake(){
        Instance = this;
    }

    public int GetLevelNumber(){
        return levelNumber;
    }

    public Vector3 GetLanderStartPosition(){
        return landerStartPositionTransform.position;
    }       

    public Transform GetCameraStartTargetTransform(){
        return cameraStartTargetTransform;
    }

    public float GetZoomedOutOrthographicSize(){
        return zoomedOutOrthographicSize;
    }
    
}
