using Unity.VisualScripting;
using UnityEngine;

public class TruckMovement : MonoBehaviour
{
    [SerializeField] private WheelCollider[] wheelColliders; // Array to hold the wheel colliders
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    void OnBrake()
    {
        foreach (WheelCollider wheel in wheelColliders)
        {
            wheel.brakeTorque = 1500f; // Apply retarder brake torque
            wheel.motorTorque = 0f; // Release motor torque
        }
    }

    void OnForward()
    {
        foreach (WheelCollider wheel in wheelColliders)
        {
            wheel.brakeTorque = 0f; // Release brake torque
            wheel.motorTorque = 500f; // Apply forward motor torque

        }

    }


}
