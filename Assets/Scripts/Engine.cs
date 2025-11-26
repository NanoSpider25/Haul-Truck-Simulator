using UnityEngine;

public class Engine
{
    // ===== PARAMETERS =====
    public float engineRPM = 1800f;
    public float P_engine_max = 2600000f;      // 2.6 MW diesel engine
    public float tauEngine = 1.5f;             // spool time constant

    public float genEff = 0.94f;

    // Motors
    public int numMotors = 2;
    public float motorPmax = 1200000f;
    public float motorTmax = 22000f;
    public float motorTstart = 35000f;
    public float gearEff = 0.92f;
    public float gearRatio = 23f;

    // Vehicle
    public float mass = 510000f;
    public float wheelRadius = 1.95f;
    public float mu = 0.85f;

    // State
    public float enginePower = 0f;     // current engine output power (W)

    // External inputs:
    public float throttle;             // 0 - 1
    public float wheelSpeed;           // m/s
    public float dt;                   // deltaTime
    public float vehicleAccel;         // output to vehicle
    public float v;                    // vehicle forward speed

    float normalForce;

    public Engine()
    {
        normalForce = mass * 9.81f * 0.5f;  // per wheel
    }


    // ========= MAIN UPDATE FUNCTION =========
    public void UpdateEngine()
    {
        // 1) Engine command power
        float enginePcmd = throttle * P_engine_max;

        // 2) Diesel engine spooling (slow response)
        enginePower += (enginePcmd - enginePower) * (dt / tauEngine);

        // 3) Electrical output from generator
        float pElec = enginePower * genEff;

        // 4) Power per motor
        float pPerMotor = Mathf.Min(pElec / numMotors, motorPmax);

        // 5) Motor speed from wheel speed
        float wheelOmega = wheelSpeed / wheelRadius;        // rad/s
        float motorOmega = wheelOmega * gearRatio;

        // 6) Motor torque (P = T * ω → T = P / ω)
        float motorTorque =
            (motorOmega > 1e-3f)
            ? Mathf.Min(motorTmax, pPerMotor / motorOmega)
            : motorTstart;

        // 7) Torque at wheel after gearing
        float torqueAtWheel = motorTorque * gearRatio * gearEff * numMotors;

        // 8) Traction force (use slip model)
        float tractionForce = ComputeTractionForce(torqueAtWheel);

        // 9) Acceleration
        vehicleAccel = tractionForce / mass;
    }


    // ===== SIMPLE TRACTION MODEL =====
    float ComputeTractionForce(float wheelTorque)
    {
        float force = wheelTorque / wheelRadius;
        float gripLimit = mu * normalForce;

        return Mathf.Clamp(force, -gripLimit, gripLimit);
    }
}

