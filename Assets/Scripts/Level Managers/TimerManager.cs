using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    /// <summary>
    /// Shows when the time limit has passed
    /// </summary>
    public Action TimerEnded;

    private static DateTime timeElapsed;
    private static string sceneName; 
    private static bool initialised = false;

    private bool timerAlmostElapsed = false;

    private bool stageCompleted = false;

    [Header("References")]
    [SerializeField] private TMPro.TextMeshProUGUI timerDisplay;

    [Header("Attributes")]
    [Tooltip("The length of the timer in seconds")]
    [SerializeField] private float timerLength;
    [Tooltip("Indicates whether this stage requires a timer. If not, set this to false")]
    [SerializeField] private bool useTimerInStage;

    private void Awake()
    {
        SceneManager.sceneLoaded += SceneLoaded;
    }
    // Start is called before the first frame update
    void Start()
    {
        if (useTimerInStage)
        {
            //enable the time display
            timerDisplay.enabled = true;
            if (!initialised)
            {
                InitialiseTimer();
            }
        }
    }

    /// <summary>
    /// Set up the timer by creating a new date time and setting its length to the timer length
    /// Sets the scene name and initialised to true so the timer can persist over tries of this stage
    /// </summary>
    void InitialiseTimer()
    {
        timeElapsed = new DateTime();
        timeElapsed = timeElapsed.AddSeconds(timerLength);
        sceneName = SceneManager.GetActiveScene().name;
        initialised = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (useTimerInStage)
        {
            SetTimer();
        }
    }

    /// <summary>
    /// Decrement the timer until it reaches 0. When it does, show time is up and end the stage.
    /// Set the timer display text to show the time as well.
    /// </summary>
    private void SetTimer()
    {
        if (stageCompleted)
        {
            //disable the timer text
            timerDisplay.enabled = false;
        }
        else
        {
            //if the timer at 0 or the timer is essentially at 0
            if (timeElapsed <= DateTime.MinValue || timerAlmostElapsed)
            {
                TimerEnded?.Invoke();
                timerDisplay.text = "Time Up!";
            }
            else
            {
                //Try to add a negative amount of seconds (catch the error in case it goes below 0)
                try
                {
                    timeElapsed = timeElapsed.AddSeconds(-Time.deltaTime);
                }
                catch (ArgumentOutOfRangeException e)
                {
                    //Means the timer is essentially finished, so set the bool to true so that the timer can end
                    timerAlmostElapsed = true;
                }
                timerDisplay.text = timeElapsed.ToString("mm:ss");
            }
        }

    }

    /// <summary>
    /// Set the stage completed bool to true, signifying the stage is over and the timer should not be changed
    /// </summary>
    public void SetStageCompleted()
    {
        stageCompleted = true;
    }

    /// <summary>
    /// Runs when the scene is loaded.
    /// Checks if the scene loaded is the scene of the stage (or some other scene)
    /// If it is a different scene, it means the stage has been exited, so reset initialised (so the timer can be initialised again) and remove the callback to the event. 
    /// </summary>
    /// <param name="scene">The scene that was loaded</param>
    /// <param name="mode"></param>
    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != sceneName && sceneName!=null)
        {
            initialised = false;
            SceneManager.sceneLoaded -= SceneLoaded;
        }
    }

}
