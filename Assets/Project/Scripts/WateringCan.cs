using UnityEngine;

public class WateringCan : MonoBehaviour
{
    [SerializeField] ParticleSystem waterParticles;
    [SerializeField] Transform Spout;

    float tiltThreshold = 130f;   
    float maxTilt = 200f;       
    float maxEmissionRate = 15f;

    ParticleSystem.EmissionModule emission;
    void Start()
    {
        emission = waterParticles.emission;
        waterParticles.Play();
        emission.rateOverTime = 0f;
    }
    void Update()
    {
        float tilt = Vector3.Angle(Spout.forward, Vector3.up);

        float t = Mathf.InverseLerp(tiltThreshold, maxTilt, tilt);
        emission.rateOverTime = t * maxEmissionRate;
    }
}
