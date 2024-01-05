using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class PlayerObjectInteractions : MonoBehaviour
{
    [Header("Attributes")]
    [Tooltip("The size of the bounce upwards when on a bounce pad.")]
    [SerializeField] private float bounceForce = 60;
    [Tooltip("The force applied to the player when on a speed up surface.")]
    [SerializeField] private float speedUpForce = 30;

    /// <summary>
    /// Invoked when the player gets on a speed up surface
    /// </summary>
    public Action<Vector3> SpeedBoost;
    /// <summary>
    /// Invoked when the player gets on a bouncepad
    /// </summary>
    public Action<Vector3> OnBouncePad;
    /// <summary>
    /// Invoked when the player is hit by spikes
    /// </summary>
    public Action HitBySpikes;

    private LayerChecks layerChecks;
    private bool spedUpOnRamp = false;
    private bool spedUpOnFloor = false;
    // Start is called before the first frame update
    void Start()
    {
        layerChecks = GetComponent<LayerChecks>();
    }

    // Update is called once per frame
    void Update()
    {
        HandleInteractions();
    }

    /// <summary>
    /// Run all Interaction functions.
    /// </summary>
    private void HandleInteractions()
    {
        BounceInteraction();
        SpeedSurfaceInteraction();
        OnSpikes();
    }

    /// <summary>
    /// When the player gets on a bounce pad. It bounces them upwards
    /// </summary>
    private void BounceInteraction()
    {
        if (layerChecks.isOnBouncePad)
        {
            OnBouncePad?.Invoke(new Vector3(0, bounceForce, 0));
        }
    }

    /// <summary>
    /// What happens when the player gets on a speed up surface.
    /// A force propels the player forward when they are on one, with the force differing depending on whether it is a ramp or a flat surface
    /// </summary>
    private void SpeedSurfaceInteraction()
    {
        //Speed up Ramp. Check for spedUpOnRamp to prevent the force being added multiple times
        if (layerChecks.isOnSpeedRamp && !spedUpOnRamp)
        {
            SpeedBoost?.Invoke(new Vector3(0, speedUpForce * Mathf.Sin(Mathf.PI / 4), speedUpForce)); //upwards force needed on ramp to move player along
            spedUpOnRamp = true;
        }
        else if (!layerChecks.isOnSpeedRamp)
        {
            spedUpOnRamp = false;
        }
        //Speed up Floor. Check for spedUpOnFloor to prevent the force being added multiple times
        if (layerChecks.isOnSpeedFloor && !spedUpOnFloor)
        {
            SpeedBoost?.Invoke(new Vector3(0, 0, speedUpForce)); //forward force for speed floor
            spedUpOnFloor = true;
        }
        else
        {
            spedUpOnFloor = false;
        }
    }

    private void OnSpikes()
    {
        if (layerChecks.isOnSpikes)
        {
            HitBySpikes?.Invoke();
        }
    }
}
