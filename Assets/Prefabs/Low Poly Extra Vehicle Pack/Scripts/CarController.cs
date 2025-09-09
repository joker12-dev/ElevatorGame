/*   Script created by: Awbmegames
     Thank you for purchasing this package! 
     This script is designed to help you imorve your project and make your development process smoother.
     If you have any questions or need support, feel free to reach out
*/



using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class CarController : MonoBehaviour
{

    [Header("Wheel Colliders")]
    public WheelCollider frontLeftCollider;
    public WheelCollider frontRightCollider;
    public WheelCollider rearLeftCollider;
    public WheelCollider rearRightCollider;

    [Header("Wheel Transforms")]
    public Transform frontLeftWheel;
    public Transform frontRightWheel;
    public Transform rearLeftWheel;
    public Transform rearRightWheel;

    [Header("Car Settings")]
    public float maxMotorTorque = 1500f;
    public float maxSteeringAngle = 30f;
    public float brakeForce = 3000f;
    public float maxSpeed = 100f;

    [Header("Audio")]
    public AudioSource engineAudio;
    public AudioSource brakeAudio;
    public float minEnginePitch = 0.7f;
    public float maxEnginePitch = 2.0f;
    public float brakeSoundThreshold = 1000f;

    [Header("Brake Particles")]
    public ParticleSystem leftBrakeSmoke;
    public ParticleSystem rightBrakeSmoke;
    [Header("Particle Settings")]
    public bool enableBrakeSmoke = true;
    private Rigidbody rb;

    [Header("Audio Settings")]
    public bool enableEngineSound = true;
    public bool enableBrakeSound = true;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float motor = maxMotorTorque * Input.GetAxis("Vertical");
        float steering = maxSteeringAngle * Input.GetAxis("Horizontal");

        float currentSpeed = rb.linearVelocity.magnitude * 3.6f;
        if (currentSpeed >= maxSpeed && Input.GetAxis("Vertical") > 0)
        {
            motor = 0;
        }

        frontLeftCollider.motorTorque = motor;
        frontRightCollider.motorTorque = motor;

        frontLeftCollider.steerAngle = steering;
        frontRightCollider.steerAngle = steering;

        if (Input.GetKey(KeyCode.Space))
        {
            ApplyBrakes(brakeForce);
            HandleBrakeEffects(true);
        }
        else
        {
            ApplyBrakes(0f);
            HandleBrakeEffects(false);
        }

        UpdateWheels();
        UpdateEngineSound();
    }

    void ApplyBrakes(float brake)
    {
        frontLeftCollider.brakeTorque = brake;
        frontRightCollider.brakeTorque = brake;
        rearLeftCollider.brakeTorque = brake;
        rearRightCollider.brakeTorque = brake;
    }

    void HandleBrakeEffects(bool isBraking)
    {
       
            if (isBraking)
            {
                if (enableBrakeSound && brakeAudio != null && !brakeAudio.isPlaying && brakeForce > brakeSoundThreshold)
                    brakeAudio.Play();

                if (enableBrakeSmoke)
                {
                    if (leftBrakeSmoke != null && !leftBrakeSmoke.isPlaying) leftBrakeSmoke.Play();
                    if (rightBrakeSmoke != null && !rightBrakeSmoke.isPlaying) rightBrakeSmoke.Play();
                }
            }
            else
            {
                if (enableBrakeSound && brakeAudio != null && brakeAudio.isPlaying)
                    brakeAudio.Stop();

                if (enableBrakeSmoke)
                {
                    if (leftBrakeSmoke != null && leftBrakeSmoke.isPlaying) leftBrakeSmoke.Stop();
                    if (rightBrakeSmoke != null && rightBrakeSmoke.isPlaying) rightBrakeSmoke.Stop();
                }
            }
        

    }


    void UpdateEngineSound()
    {
        if (!enableEngineSound || engineAudio == null) return;

        float speedPercent = rb.linearVelocity.magnitude / (maxSpeed / 3.6f);
        engineAudio.pitch = Mathf.Lerp(minEnginePitch, maxEnginePitch, speedPercent);
    }

    void UpdateWheels()
    {
        UpdateSingleWheel(frontLeftCollider, frontLeftWheel);
        UpdateSingleWheel(frontRightCollider, frontRightWheel);
        UpdateSingleWheel(rearLeftCollider, rearLeftWheel);
        UpdateSingleWheel(rearRightCollider, rearRightWheel);
    }

    void UpdateSingleWheel(WheelCollider collider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);
        wheelTransform.position = pos;
        wheelTransform.rotation = rot;
    }

}
