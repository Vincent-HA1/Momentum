using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingPlatform : MonoBehaviour
{
    [Header("Attributes")]
    [Tooltip("The axis which the platform will rotate around")]
    [SerializeField] private Vector3 axis;
    [Tooltip("The speed of rotation")]
    [SerializeField] private float rotationSpeed = 200;

    private MeshRenderer meshRenderer;
    private void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        RotatePlatform();
    }

    /// <summary>
    /// Rotate the platform around the specified axis with the set rotation speed
    /// </summary>
    void RotatePlatform()
    {
        transform.RotateAround(meshRenderer.bounds.center, axis, rotationSpeed * Time.deltaTime);
    }

}
