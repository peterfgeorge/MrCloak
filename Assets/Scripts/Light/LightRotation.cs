using MrCloak.Utilities;
using UnityEngine;

namespace MrCloak.Light
{
    public class LightRotation : MonoBehaviour
    {
        private Transform rotationPointTransform;

        public float rotationStartAngle = 0f;
        public float rotationEndAngle = 180f;
        public float waitTime = 1f;
        public float maxSpeed = 90f;
        public float accelTime = 2f;
        public AnimationCurve accelerationCurve;
        public bool circular = false; // NEW toggle for continuous rotation

        private RotationMotionHelper motionHelper;
        private float decelDistance;

        private float currentTime = 0f;
        private bool isWaiting = false;

        private float accelTimer = 0f;
        private float decelTimer = 0f;

        private float currentAngle = 0f;
        private float totalRotationDistance = 0f;
        private float startAngle = 0f;
        private float goalAngle = 0f;

        public bool clockwise = true;
        float rotationAmount;

        public Animator lighthouseGraphicAnimator;

        void Start()
        {
            rotationPointTransform = transform.Find("RotationPoint");
            if (rotationPointTransform == null)
            {
                Debug.LogError("RotationPoint child not found!");
                return;
            }

            motionHelper = new RotationMotionHelper(accelerationCurve, accelTime, maxSpeed);

            startAngle = rotationStartAngle;
            goalAngle = rotationEndAngle;
            if (clockwise) {
                totalRotationDistance = 360 - Mathf.Abs(goalAngle - startAngle);
            } else {
                totalRotationDistance = Mathf.Abs(goalAngle - startAngle);
            }

            decelDistance = motionHelper.GetDecelerationDistance();

            //set the rotation point to the start angle
            rotationPointTransform.Rotate(Vector3.forward, startAngle);
            currentAngle = startAngle;
            isWaiting = false;
            currentAngle = 0f;

            // Debug.Log($"[Start] From {startAngle} to {goalAngle}, totalRotationDistance: {totalRotationDistance}, decelDistance: {decelDistance}");
        }

        void Update()
        {
            float directionMultiplier = clockwise ? -1f : 1f;

            if (circular)
            {
                rotationAmount = maxSpeed * Time.deltaTime * directionMultiplier;
                rotationPointTransform.Rotate(Vector3.forward, rotationAmount);
                currentAngle += rotationAmount;
                return;
            }

            if (isWaiting)
            {
                currentTime += Time.deltaTime;
                //Debug.Log($"[Waiting] Timer: {currentTime}/{waitTime}");
                if (currentTime >= waitTime)
                {
                    isWaiting = false;
                    currentTime = 0f;
                    accelTimer = 0f;
                    decelTimer = 0f;
                    currentAngle = 0f;

                    clockwise = !clockwise;
                    startAngle = goalAngle;
                    goalAngle = clockwise ? rotationEndAngle : rotationStartAngle;
                    // Debug.Log("Running");
                    // Debug.Log($"[Switching Direction] New start: {startAngle}, goal: {goalAngle}, totalDistance: {totalRotationDistance}");
                }
                return;
            }

            float angleRemaining = totalRotationDistance - currentAngle;
            //Debug.Log("ANGLE REMAINING: " + angleRemaining);
            float speed;

            if (angleRemaining <= decelDistance)
            {
                decelTimer += Time.deltaTime;
                float multiplier = motionHelper.GetDecelerationMultiplier(decelTimer);
                speed = maxSpeed * multiplier;
                //Debug.Log($"[Decelerating] Timer: {decelTimer:F2}, Multiplier: {multiplier:F2}, Speed: {speed:F2}");

                if (speed <= 0.01f)
                {
                    //Debug.Log("[Deceleration Stuck] Speed too low, snapping to end.");
                    float remainingRotation = directionMultiplier * (totalRotationDistance - currentAngle);
                    rotationPointTransform.Rotate(Vector3.forward, remainingRotation);
                    currentAngle = totalRotationDistance;
                    isWaiting = true;
                    return;
                }
            }
            else
            {
                accelTimer += Time.deltaTime;
                float multiplier = motionHelper.GetAccelerationMultiplier(accelTimer);
                speed = maxSpeed * multiplier;
                //Debug.Log($"[Accelerating] Timer: {accelTimer:F2}, Multiplier: {multiplier:F2}, Speed: {speed:F2}");
            }

            rotationAmount = speed * Time.deltaTime * directionMultiplier;

            if (Mathf.Abs(currentAngle + Mathf.Abs(rotationAmount)) > totalRotationDistance)
            {
                rotationAmount = directionMultiplier * (totalRotationDistance - currentAngle);
                //Debug.Log("[Clamp] Adjusted rotation to avoid overshoot.");
            }

            rotationPointTransform.Rotate(Vector3.forward, rotationAmount);
            currentAngle += Mathf.Abs(rotationAmount);

            //Debug.Log($"[Rotating] Amount: {rotationAmount:F2}, CurrentAngle: {currentAngle:F2}/{totalRotationDistance}");

            if (currentAngle >= totalRotationDistance)
            {
                //Debug.Log("[Reached Goal] Waiting begins.");
                currentAngle = totalRotationDistance;
                isWaiting = true;
            }
        }

        private void LateUpdate()
        {
            Transform rotationPoint = transform.Find("RotationPoint");
            if (rotationPoint == null)
            {
                // Debug.LogWarning("Rotation Point not found");
                return;
            }

            float angle = rotationPoint.eulerAngles.z;
            // Debug.Log($"Current Angle: {angle}");

            float normalizedTime = angle switch
            {
                >= 65f and < 100f => FrameToNormalizedTime(2),
                >= 45f and < 65f => FrameToNormalizedTime(3),
                >= 20f and < 45f => FrameToNormalizedTime(4),
                >= -1f and < 20f or >= 341f and <= 360f => FrameToNormalizedTime(5),
                >= 316f and < 341f => FrameToNormalizedTime(6),
                >= 295f and < 316f => FrameToNormalizedTime(7),
                >= 265f and < 295f => FrameToNormalizedTime(8),
                _ => FrameToNormalizedTime(1)
            };
        
            // Debug.Log($"Normalized Time: {normalizedTime}");
            lighthouseGraphicAnimator.Play("Rotation", 0, normalizedTime);
        }

        // Converts a frame number to a normalized time value for the animation (0.0 to 1.0)
        private float FrameToNormalizedTime(int logicalFrame)
        {
            return logicalFrame / 10f;
        }
    }
}
