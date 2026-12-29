using UnityEngine;
using UnityEngine.InputSystem;


public class Touchdetector : MonoBehaviour
{
    [SerializeField] private GameObject mobileJoystickUI;
    
    
    public static Touchdetector Instance { get; private set; }
    

    private void Start()
    {
        if (mobileJoystickUI != null)
            mobileJoystickUI.SetActive(false);
    }
    private void Update(){
        if (Touchscreen.current != null){
            mobileJoystickUI.SetActive(true);
            
        }
    }
    private void Awake(){
        Instance = this;
    }
    
    
    public void OnControlsChanged(PlayerInput input)
    {
        bool isTouch = input.currentControlScheme == "Touch";
        Debug.Log(isTouch);
        mobileJoystickUI.SetActive(isTouch);
    }
    public void TouchTabPress(){
        Debug.Log("Tab is pressed");
        mobileJoystickUI.SetActive(!mobileJoystickUI.activeSelf);
    }

}
