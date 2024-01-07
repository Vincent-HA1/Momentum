using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class FinishZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MeshRenderer starMesh;
    [SerializeField] private Material clearedStageMaterial;
    [SerializeField] private GameObject idleEffect;

    /// <summary>
    /// Run when the player enters the finish zone collider. Checks if the stage should end
    /// </summary>
    public event Action EnterFinishZone;

    private void Start()
    {
        idleEffect.SetActive(false);
    }

    /// <summary>
    /// Handles collision with player
    /// When the player collides with the finish zone, invoke the event (to check if the stage should end)
    /// </summary>
    /// <param name="other">The collider this object is colliding with</param>
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag=="Player")
        {
            EnterFinishZone?.Invoke();
        }
    }

    /// <summary>
    /// Turns on the effect for the finish zone star and sets the material to show the stage has been cleared
    /// </summary>
    public void ShowTheFinishZoneIsOpen()
    {
        idleEffect.SetActive(true);
        starMesh.material = clearedStageMaterial;
    }
}
