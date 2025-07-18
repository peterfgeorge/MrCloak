using UnityEngine;

namespace MrCloak.Utilities
{
    public class RotationMotionHelper
    {
        private AnimationCurve curve;
        private float accelTime;
        private float maxSpeed;
        private float curveArea;

        public RotationMotionHelper(AnimationCurve accelerationCurve, float accelerationTime, float maximumSpeed)
        {
            curve = accelerationCurve;
            accelTime = accelerationTime;
            maxSpeed = maximumSpeed;
            curveArea = ComputeCurveArea(curve); // only compute once
        }

        // Calculates the total distance (in degrees) needed to decelerate to 0 speed
        public float GetDecelerationDistance()
        {
            return curveArea * maxSpeed * accelTime;
        }

        // Gets the current speed multiplier for a given time into the acceleration phase (0 to accelTime)
        public float GetAccelerationMultiplier(float time)
        {
            float t = Mathf.Clamp01(time / accelTime);
            return curve.Evaluate(t);
        }

        // Gets the current speed multiplier for a given time into the deceleration phase (0 to accelTime)
        public float GetDecelerationMultiplier(float t)
        {
            float clampedTime = Mathf.Clamp01(1f - t / accelTime); // assuming decel is reversed accel
            return curve.Evaluate(clampedTime);
        }

        // Numerically integrate the curve to get total area using trapezoidal rule
        private float ComputeCurveArea(AnimationCurve c, int steps = 100)
        {
            float area = 0f;
            float dt = 1f / steps;
            for (int i = 0; i < steps; i++)
            {
                float t1 = i * dt;
                float t2 = (i + 1) * dt;
                float v1 = c.Evaluate(t1);
                float v2 = c.Evaluate(t2);
                area += (v1 + v2) * 0.5f * dt;
            }
            return area;
        }
    }
}
