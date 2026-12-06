using System;
using Unity.VisualScripting;
using UnityEngine;

public class RotatePlatform : MonoBehaviour
{
    [SerializeField] private float rotationInterval;
    [SerializeField] private float rotationAngle;
    [SerializeField] private float rotationSpeed;
    private Quaternion nextRotatePosition;
    private Rigidbody rb;

    private void Start()
    {
       InvokeRepeating(nameof(CalculateNewRotation), rotationInterval, rotationInterval);
    }

    private void Update()
    {
        rotateThePlatform();
    }
    private void rotateThePlatform()
    {
        transform.rotation = Quaternion.RotateTowards(transform.rotation, nextRotatePosition, rotationSpeed);
       
    }

    private void CalculateNewRotation()
    {
        nextRotatePosition = transform.rotation * Quaternion.Euler(0, rotationAngle, 0);
    }

}
