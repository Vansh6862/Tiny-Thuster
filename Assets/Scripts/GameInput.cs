using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInput : MonoBehaviour
{

    public static GameInput Instance { get; private set; }

    private LanderInput landerInput;

    private void Awake(){
        Instance = this;
        landerInput = new LanderInput();
        landerInput.Enable();
    }

    private void OnDestroy(){
        landerInput.Disable();
    }

    public bool IsUpActionPressed(){
        return landerInput.Lander.LanderUp.IsPressed();
    }

    public bool IsLeftActionPressed(){
        return landerInput.Lander.LanderLeft.IsPressed();
    }

    public bool IsRightActionPressed(){
        return landerInput.Lander.LanderRight.IsPressed();
    }

    public bool IsTabActionPressed(){
        return landerInput.Lander.TabKey.IsPressed();
    }

    public bool IsGamePadClickActionPressed(){
        return landerInput.Lander.GamePadClick.IsPressed();
    }

    public Vector2 GetMovementInputVector2(){
        return landerInput.Lander.Movement.ReadValue<Vector2>();
    }
}
