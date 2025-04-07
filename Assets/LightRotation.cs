using UnityEngine;

public class LightRotation : MonoBehaviour
{
    
    private Transform rotationPointTransform;
    private GameObject rotationPoint;
    public float rotationStartAngle = 0f;
    public float rotationEndAngle = 360f;
    public float rotationSpeed = 1f;
    public float rotationAcceleration = 0.1f;

    void Start()
    {
        rotationPointTransform = transform.Find("RotationPoint");
        rotationPoint = new GameObject("RotationPoint");
    }

    void Update()
    {
        rotationPointTransform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
}
