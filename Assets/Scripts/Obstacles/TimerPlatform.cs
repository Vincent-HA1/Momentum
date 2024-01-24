using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TimerPlatform : MonoBehaviour, ImpermanentObstacles
{
    [Header("Attributes")]
    [Tooltip("The layers of the player")]
    [SerializeField] private LayerMask playerLayer;
    [Tooltip("How long it takes for the platform to disappear once the player has jumped onto it")]
    [SerializeField] private float timerDuration = 2;

    [Header("References")]
    [Tooltip("The Canvas that shows the two timer circles")]
    [SerializeField] private GameObject canvas;
    [Tooltip("The image that will be filled to show the progress of the timer. It is a child object of the platform")]
    [SerializeField] private Image redTimerCircle;

    private MeshCollider meshCollider;
    private Vector3 platformSize;

    private bool playerGotOnThePlatform = false;
    private float timer;
    private float fillSpeed;
    // Start is called before the first frame update
    void Start()
    {
        InitialiseTimer();
    }

    /// <summary>
    /// Gets the mesh collider, set the size and sets up the timer to start at the specified duration.
    /// </summary>
    void InitialiseTimer()
    {
        meshCollider = GetComponent<MeshCollider>();
        canvas.SetActive(false); //set images not to show to begin with
        platformSize = meshCollider.bounds.size;
        timer = timerDuration;
        fillSpeed = 1 / timerDuration; //fillspeed is worked out from how long it will take for the timer to end. 1 is the max fillAmount
    }

    // Update is called once per frame
    void Update()
    {
        CheckForPlayer();
        ReduceTimer();
    }

    /// <summary>
    /// Counts down the timer and changes the fill amount of the timer circle
    /// When the timer ends, disables the platform
    /// </summary>
    private void ReduceTimer()
    {
        if (playerGotOnThePlatform)
        {
            //Enable circle graphic
            if(!canvas.activeInHierarchy)
            {
                canvas.SetActive(true);
            }
            redTimerCircle.fillAmount += fillSpeed * Time.deltaTime;
            timer -= Time.deltaTime;
            if (timer <= 0 && gameObject.activeInHierarchy)
            {
                DisablePlatform();
            }
        }
    }

    /// <summary>
    /// Deactivates the gameobject
    /// </summary>
    private void DisablePlatform()
    {
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Checks if the player is standing on the moving platform
    /// If so, stores the player's transform
    /// </summary>
    private void CheckForPlayer()
    {
        var halfBoxSize = platformSize / 2; //get the halfExtents by dividing by two. 
        Collider[] colliders = Physics.OverlapBox(meshCollider.bounds.center + new Vector3(0, 0.1f, 0), halfBoxSize, Quaternion.identity, playerLayer, QueryTriggerInteraction.Ignore); //have the box start slightly above the center to check a bit above the platform
        if (colliders.Length > 0)
        {
            playerGotOnThePlatform = true; //Means player has gotten on the platform now
        }
    }


    /// <summary>
    /// The reset function for the timer platform. Renables the platform and resets the timer, as well as sets the bool that signifies the player's presence to false
    /// Also resets the timer circle graphic
    /// </summary>

    public void Reset()
    {
        playerGotOnThePlatform = false;
        timer = timerDuration;
        gameObject.SetActive(true);
        canvas.SetActive(false); //disable graphic again
        redTimerCircle.fillAmount = 0;
    }

}
