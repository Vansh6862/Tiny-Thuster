using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class Lander : MonoBehaviour
{

    public static Lander Instance { get;private set; }
    private const float GRAVITY_NORMAL = 0.8f;

    Rigidbody2D rb;

    float RotationalSpeed = 0.6f;
    float UpwardForce = 14f;
    private float FuelAmount = 10f;
    private State state;
    public event EventHandler OnUpForce;
    public event EventHandler OnRightForce;
    public event EventHandler OnLeftForce;
    public event EventHandler NoThruster;
    public event EventHandler AddScore;
    public event EventHandler OnFuelPickup;
    public event EventHandler <OnStateChangeEventArgs> OnStateChange;
    public class OnStateChangeEventArgs:EventArgs{
        public State state;
    }

    public event EventHandler <OnLandedEventArgs> OnLanded;
    public class OnLandedEventArgs:EventArgs{
        public int score;
        public float dotVector;
        public float landingSpeed;
        public LandingType landingType;
    }

    public enum LandingType {
        Success,
        TooMuchSpeed,
        TooMuchSteppedAngle,
        WrongLandingArea,
    }
    
    public enum State {
        WaitingToStart,
        Normal,
        GameOver,
    }
    void Start()
    {
        Debug.Log("Start");
    }
    private void Awake(){
        rb = GetComponent<Rigidbody2D>();
        Instance = this;
        state = State.WaitingToStart;
        rb.gravityScale = 0f;

    }

    private void ConsumeFuel(){
        float FuelConsume = 1f;
        FuelAmount -= FuelConsume * Time.deltaTime;
    }

    private void FixedUpdate(){
        NoThruster?.Invoke(this,EventArgs.Empty);
        if (Keyboard.current == null) return;

        switch (state)
        {
            default:
            case State.WaitingToStart:
                if (
                    GameInput.Instance.IsUpActionPressed() ||
                    GameInput.Instance.IsLeftActionPressed() ||
                    GameInput.Instance.IsRightActionPressed() ||
                    GameInput.Instance.GetMovementInputVector2() != Vector2.zero)
                {
                    SetState(State.Normal);
                    rb.gravityScale = GRAVITY_NORMAL;
                }
                if (GameInput.Instance.IsTabActionPressed()){
                    Touchdetector.Instance.TouchTabPress();
                }
            
                break;
            case State.Normal:
                // checking  Fuel
                if (FuelAmount <= 0){
                    return;
                }
                // Fuel consumption
                if (FuelAmount > 10f){
                    FuelAmount = 10f;
                }
                if (
                    GameInput.Instance.IsUpActionPressed() ||
                    GameInput.Instance.IsLeftActionPressed() ||
                    GameInput.Instance.IsRightActionPressed() ||
                    GameInput.Instance.GetMovementInputVector2() != Vector2.zero
                ){
                    ConsumeFuel();
                    // Debug.Log(FuelAmount);
                }
    
                // movement mechanics
                float GamePadDeadZone = 0.1f;

                if (GameInput.Instance.IsUpActionPressed() || GameInput.Instance.GetMovementInputVector2().y > GamePadDeadZone){
                    rb.AddForce(UpwardForce*transform.up);
                    OnUpForce?.Invoke(this,EventArgs.Empty);
                }

                if (GameInput.Instance.IsLeftActionPressed() || GameInput.Instance.GetMovementInputVector2().x < -GamePadDeadZone){
                    rb.AddTorque(RotationalSpeed*2);
                    OnLeftForce?.Invoke(this,EventArgs.Empty);
                }

                if (GameInput.Instance.IsRightActionPressed() || GameInput.Instance.GetMovementInputVector2().x > GamePadDeadZone){
                    rb.AddTorque(RotationalSpeed*-2);
                    OnRightForce?.Invoke(this,EventArgs.Empty);
                }

                if (GameInput.Instance.IsTabActionPressed()){
                    Touchdetector.Instance.TouchTabPress();
                }
                break;
            case State.GameOver:
                break;

        }
    }

    private void SetState(State state){
        this.state = state;
        OnStateChange?.Invoke(this,new OnStateChangeEventArgs{
            state = state,
        });

    }

    // collision mechanics

    private void OnCollisionEnter2D(Collision2D collision2D){
        int Score = GameManager.Instance.getscore();
        float landingVelocity = 4f;
        float dotvector = Vector2.Dot(Vector2.up,transform.up);
        float mindot = .9f;
        if (collision2D.relativeVelocity.magnitude> landingVelocity){
            Debug.Log("To much speed");
            OnLanded?.Invoke(this, new OnLandedEventArgs {
            landingType = LandingType.TooMuchSpeed,
            dotVector = dotvector,
            landingSpeed = collision2D.relativeVelocity.magnitude,
            score = 0,
            });
            SetState(State.GameOver);
            return;

        }
        Debug.Log("Good LandingSpeed");

        if (dotvector< mindot){
            Debug.Log("Too much angle");
            OnLanded?.Invoke(this, new OnLandedEventArgs {

            landingType = LandingType.TooMuchSteppedAngle,
            dotVector = dotvector,
            landingSpeed = collision2D.relativeVelocity.magnitude,
            score = 0,
            });
            SetState(State.GameOver);
            return;
        }
        Debug.Log("Good Angle");

        if (!collision2D.gameObject.TryGetComponent(out LandingPad landingPad)){
            Debug.Log("Crashed on terrain");
            OnLanded?.Invoke(this, new OnLandedEventArgs {
            landingType = LandingType.WrongLandingArea,
            dotVector = 0f,
            landingSpeed = 0f,
            score = 0,
            });
            SetState(State.GameOver);
            return;
        }
        OnLanded?.Invoke(this, new OnLandedEventArgs {
            landingType = LandingType.Success,
            dotVector = dotvector,
            landingSpeed = collision2D.relativeVelocity.magnitude,
            score = Score,
        });
        SetState(State.GameOver);
    }

    // Fuel mechanics
    private void OnTriggerEnter2D(Collider2D collider2D){
        if (collider2D.gameObject.TryGetComponent(out FuelPickup fuelPickup)){
            float FuelTank = 10f;
            FuelAmount += FuelTank;
            fuelPickup.Destroyself();
            OnFuelPickup?.Invoke(this,EventArgs.Empty);

        }

        // Coin mechanics
        if (collider2D.gameObject.TryGetComponent(out CoinPickup coinPickup)){
            coinPickup.Destroyself();
            AddScore?.Invoke(this,EventArgs.Empty);
        } 
    }

    public float getfuel(){
        return FuelAmount;
    }

    public float GetSpeedX(){
        return rb.linearVelocityX;
    }

    public float GetSpeedY(){
        return rb.linearVelocityY;
    }


}
