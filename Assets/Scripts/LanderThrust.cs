using UnityEngine;

public class LanderThrust : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private ParticleSystem leftThrustParticleSystem;
    [SerializeField] private ParticleSystem middleThrustParticleSystem;
    [SerializeField] private ParticleSystem rightThrustParticleSystem;
    [SerializeField] private GameObject landerExplosionVfx;

    private Lander lander;

    private void Awake(){
        lander = GetComponent<Lander>();

        lander.OnUpForce += Lander_OnUpForce;
        lander.OnLeftForce += Lander_OnLeftForce;
        lander.OnRightForce += Lander_OnRightForce;
        lander.NoThruster += Lander_NoThruster;
        SetEnableThruster(leftThrustParticleSystem , false);
        SetEnableThruster(middleThrustParticleSystem , false);
        SetEnableThruster(rightThrustParticleSystem , false); 
    }
    private void Start(){
        lander.OnLanded += Lander_OnLanded;
    }

    private void Lander_OnLanded(object sender,Lander.OnLandedEventArgs e ){
        switch(e.landingType) {
            case Lander.LandingType.TooMuchSpeed:
            case Lander.LandingType.TooMuchSteppedAngle:
            case Lander.LandingType.WrongLandingArea: 
                //Crash!
                Instantiate(landerExplosionVfx,transform.position,Quaternion.identity);
                gameObject.SetActive(false);
                break;
        }
    }

    private void Lander_NoThruster(object sender, System.EventArgs e){
        SetEnableThruster(leftThrustParticleSystem , false);
        SetEnableThruster(middleThrustParticleSystem , false);
        SetEnableThruster(rightThrustParticleSystem , false); 
    }

    private void Lander_OnUpForce(object sender, System.EventArgs e){
        SetEnableThruster(leftThrustParticleSystem , true);
        SetEnableThruster(middleThrustParticleSystem , true);
        SetEnableThruster(rightThrustParticleSystem , true);
    }
    private void Lander_OnLeftForce(object sender, System.EventArgs e){
        SetEnableThruster(leftThrustParticleSystem , false);
        SetEnableThruster(rightThrustParticleSystem , true);
    }
    private void Lander_OnRightForce(object sender, System.EventArgs e){
        SetEnableThruster(leftThrustParticleSystem , true);
        SetEnableThruster(rightThrustParticleSystem , false);
    }

    private void SetEnableThruster(ParticleSystem particleSystem , bool enabled){
        ParticleSystem.EmissionModule emissionModule = particleSystem.emission;
        emissionModule.enabled = enabled;
    }


}
