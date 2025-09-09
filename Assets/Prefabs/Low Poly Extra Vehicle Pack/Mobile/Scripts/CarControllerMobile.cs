/*   Script created by: Awbmegames
     Thank you for purchasing this package! 
     This script is designed to help you imorve your project and make your development process smoother.
     If you have any questions or need support, feel free to reach out
*/



using System.Collections;
using System.Collections.Generic;
using UnityEngine;


using UnityEngine.UI;


using UnityEngine.EventSystems;

public class CarControllerMobile : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel Transforms")]
    public Transform frontLeftTransform;
    public Transform frontRightTransform;
    public Transform rearLeftTransform;
    public Transform rearRightTransform;

    [Header("Car Settings")]
    public float maxMotorTorque = 1500f;
    public float maxSteerAngle = 30f;
    public float brakeForce = 3000f;

    [Header("Mobile Input")]
    public MobileJoystick mobileJoystick;
    

    private bool isAccelerating = false;
    private bool isBraking = false;

    [Header("Optional Effects")]
    public bool enableSmoke = true;
    public bool enableBrakeSound = true;
    public ParticleSystem[] smokeEffects;
    public AudioSource brakeAudio;

    void Update()
    {
        float steerInput = mobileJoystick.Horizontal;
        float motorInput = isAccelerating ? maxMotorTorque : 0f;
        float brakeInput = isBraking ? brakeForce : 0f;

        // Apply steering
        frontLeft.steerAngle = steerInput * maxSteerAngle;
        frontRight.steerAngle = steerInput * maxSteerAngle;

        // Apply motor and brake
        rearLeft.motorTorque = motorInput;
        rearRight.motorTorque = motorInput;

        rearLeft.brakeTorque = brakeInput;
        rearRight.brakeTorque = brakeInput;

        UpdateWheelVisuals();
        HandleOptionalEffects();
    }

    void UpdateWheelVisuals()
    {
        UpdateWheelPose(frontLeft, frontLeftTransform);
        UpdateWheelPose(frontRight, frontRightTransform);
        UpdateWheelPose(rearLeft, rearLeftTransform);
        UpdateWheelPose(rearRight, rearRightTransform);
    }

    void UpdateWheelPose(WheelCollider collider, Transform trans)
    {
        Vector3 pos;
        Quaternion rot;
        collider.GetWorldPose(out pos, out rot);
        trans.position = pos;
        trans.rotation = rot;
    }

    void HandleOptionalEffects()
    {
        if (enableSmoke && smokeEffects != null)
        {
            foreach (var smoke in smokeEffects)
            {
                if (smoke == null) continue;
                if (isBraking && !smoke.isPlaying)
                    smoke.Play();
                else if (!isBraking && smoke.isPlaying)
                    smoke.Stop();
            }
        }

        if (enableBrakeSound && brakeAudio != null)
        {
            if (isBraking && !brakeAudio.isPlaying)
                brakeAudio.Play();
            else if (!isBraking && brakeAudio.isPlaying)
                brakeAudio.Stop();
        }
    }

    //  These methods are linked to UI EventTriggers
    public void SetGasTrue() => isAccelerating = true;
    public void SetGasFalse() => isAccelerating = false;

    public void SetBrakeTrue() => isBraking = true;
    public void SetBrakeFalse() => isBraking = false;
}
