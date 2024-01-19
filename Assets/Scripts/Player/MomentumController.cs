using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class MomentumController : MonoBehaviour
{
    /// <summary>
    /// Indicates when the player has released the momentum they have stored
    /// </summary>
    public event Action<Vector3> OnMomentumReleased;
    [Header("References")]
    [SerializeField] private ParticleSystem particleEffect;
    [SerializeField] private ParticleSystem particleEffect2;
    [SerializeField] private Transform momentumArrow;

    [Header("Attributes")]
    [Tooltip("How long it takes for the momentum to be stored.")]
    [SerializeField] private float momentumStoreTime = 2; 

    private CharacterController characterController;
    private LayerChecks layerChecks;
    private PoleSwinging poleSwingController;
    private PlayerInputs playerInput; //gets the inputs from the player 

    private bool momentumStored = false;
    private float momentumTimer = 0; //stores how long the momentum store button has been held
    private bool usedMomentumCharge = false;
    private bool showingArrow = false;
    private Vector2 lastGroundMoveDir;
    private float _groundDirBufferTime = 0.1f; //how long the ground direction is stored when the player has stopped moving 
    private float timeLastGroundDirStored; //stores the last time the ground direction was stored to check whether we can overwrite it as enough time has passed
    private Vector3 storedMomentumForce;
    // Start is called before the first frame update
    void Start()
    {
        GetComponents();
    }

    /// <summary>
    /// Gets all the components needed from this gameobject
    /// </summary>
    void GetComponents()
    {
        playerInput = GetComponent<PlayerInputs>();
        characterController = GetComponent<CharacterController>();
        layerChecks = GetComponent<LayerChecks>();
        poleSwingController = GetComponent<PoleSwinging>();
    }

    // Update is called once per frame
    void Update()
    {
        //Increment the momentum timer while the button is held.
        if (playerInput.storeMomentumPressed && !usedMomentumCharge)
        {
            AddToMomentumTimer();
        }
        //Enable charging when back on the ground
        if (layerChecks.isGrounded)
        {
            usedMomentumCharge = false;
        }
        SetGroundDir();
        ShowMomentumEffects();
        //Release momentum when the player has let go of the button
        if (!playerInput.storeMomentumPressed)
        {
            ReleaseMomentum();
        }
    }
    /// <summary>
    /// Adds to the momentum timer and checks if it has been held for 2 seconds. If so, momentum has been charged enough
    /// </summary>
    private void AddToMomentumTimer()
    {
        //add time
        momentumTimer += Time.deltaTime;
        if (momentumTimer >= momentumStoreTime)
        {
            momentumStored = true;
        }
    }

    /// <summary>
    /// Stores the last ground direction moved in.
    /// If the player has stopped moving, keeps this direction in a buffer for a short time to allow for it to be used in momentum calculations.
    /// </summary>
    void SetGroundDir()
    {
        if (playerInput.moveDir != Vector2.zero || playerInput.moveDir == Vector2.zero && Time.time - timeLastGroundDirStored > _groundDirBufferTime)
        {
            lastGroundMoveDir = playerInput.moveDir;
            timeLastGroundDirStored = Time.time;
        }
    }
    /// <summary>
    /// Plays the various graphical effects that play when storing momentum
    /// </summary>
    private void ShowMomentumEffects()
    {
        if (!usedMomentumCharge)
        {
            //Play the relevant effects for each stage of storing momentum
            if (momentumStored)
            {
                PlayStoredEffect();
                SetMomentumForce();
                ShowArrow();
            }
            else if (playerInput.storeMomentumPressed)
            {
                PlayStoringEffect();
            }
            else
            {
                StopAllEffects();
            }
        }

    }

    /// <summary>
    /// Plays the relevant particle effect for storing momentum
    /// </summary>
    private void PlayStoringEffect()
    {
        if (!particleEffect.isPlaying)
        {
            particleEffect.time = 0;
            particleEffect.Play();
        }
    }

    /// <summary>
    /// Plays the relevant particle effect for when momentum stored
    /// </summary>
    private void PlayStoredEffect()
    {
        if (!particleEffect2.isPlaying)
        {
            StopAllEffects();
            particleEffect2.time = 0;
            particleEffect2.Play();
        }
    }

    /// <summary>
    /// Turn off all momentum effects
    /// </summary>
    private void StopAllEffects()
    {
        particleEffect.Clear();
        particleEffect.Stop();
        particleEffect2.Clear();
        particleEffect2.Stop();
        momentumArrow.gameObject.SetActive(false);
    }

    /// <summary>
    /// Gets the momentum force depending on whether the player is on the ground or in the air. 
    /// The direction of the momentum is the opposite to the current direction the player is moving in.
    /// </summary>
    private void SetMomentumForce()
    {
        if (layerChecks.isGrounded)
        {
            storedMomentumForce = new Vector3(-lastGroundMoveDir.x, 0, -lastGroundMoveDir.y);
        }
        else
        {
            storedMomentumForce = -characterController.velocity;
        }
    }

    /// <summary>
    /// Shows an arrow that points in the direction the momentum will take the player after it has been released. 
    /// </summary>
    private void ShowArrow()
    {
        //if the arrow is not active, activate it. To begin with, set its rotation immediately
        if(!momentumArrow.gameObject.activeInHierarchy && storedMomentumForce != Vector3.zero)
        {
            momentumArrow.gameObject.SetActive(true);
            if (!showingArrow)
            {
                momentumArrow.transform.rotation = Quaternion.LookRotation(-storedMomentumForce.normalized); //set rotation immediately upon being enabled the first time
                showingArrow = true; //we have now started showing the arrow
            }
        }
        if (storedMomentumForce != Vector3.zero)
        {
            momentumArrow.transform.rotation = Quaternion.RotateTowards(momentumArrow.transform.rotation, Quaternion.LookRotation(-storedMomentumForce.normalized), 1000 * Time.deltaTime);
        }
        else
        {
            momentumArrow.gameObject.SetActive(false); //no force so disable arrow
        }
    }
    /// <summary>
    /// Invoke release momentum event if the momentum has been stored, and reset the timers and the bools
    /// </summary>
    private void ReleaseMomentum()
    {
        //Prevent further storing momentum until the player has landed
        if(momentumStored)
        {
            OnMomentumReleased?.Invoke(storedMomentumForce);
            //Doesnt do anything on a pole
            if (!poleSwingController.isOnPole)
            {
                usedMomentumCharge = true;
            }
            StopAllEffects();
        }
        momentumTimer = 0;
        showingArrow = false;
        momentumStored = false;

    }
    /// <summary>
    /// Run to reset the momentum charge (and allow the player to store momentum again)
    /// </summary>
    public void AllowMomentumStoringAgain()
    {
        usedMomentumCharge = false;
    }
}
