using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PauseInputs pauseInputs;
    [SerializeField] private GameObject PauseMenu;
    [SerializeField] private Animator sceneFadeAnimator;
    [SerializeField] private Button ContinueButton;
    [SerializeField] private Button QuitButton;
    [SerializeField] private EventSystem eventSystem;

    [Header("Attributes")]
    [SerializeField] private string sceneToQuitTo;
    public static bool isPaused = false;

    // Start is called before the first frame update
    void Start()
    {
        SetUpPauseMenu();
    }

    /// <summary>
    /// Turns the pause menu off initially and adds event listeners to the on click events of the continue and quit buttons.
    /// </summary>
    void SetUpPauseMenu()
    {
        PauseMenu.SetActive(false);
        ContinueButton.onClick.AddListener(UnPause);
        QuitButton.onClick.AddListener(ReturnToPreviousScene);
    }

    // Update is called once per frame
    void Update()
    {
        CheckForPauseInputs();
    }

    /// <summary>
    /// Checks the pause inputs and pauses and unpauses accordingly.
    /// The pause button can also unpause if the game is already paused
    /// Otherwise, the unpause/return button also unpauses the game
    /// </summary>
    private void CheckForPauseInputs()
    {
        //Pause button pauses and unpauses the game
        if (pauseInputs.pausePressed)
        {
            if (isPaused)
            {
                UnPause();
            }
            else
            {
                Pause();
            }
        }
        //Unpause button unpauses the game
        else if (pauseInputs.unPausePressed && isPaused)
        {
            UnPause();
        }
    }

    /// <summary>
    /// Activates the pause menu and sets time scale to 0. 
    /// Also selects the continue button to begin with using the event system
    /// </summary>
    private void Pause()
    {
        Time.timeScale = 0;
        PauseMenu.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(ContinueButton.gameObject);
        isPaused = true;
    }

    /// <summary>
    /// Deactivates the pause menu, and returns time scale to normal
    /// </summary>
    private void UnPause()
    {
        PauseMenu.SetActive(false);
        isPaused = false;
        Time.timeScale = 1;
    }

    /// <summary>
    /// Run when the quit button is clicked. Returns to the previous scene. The scene returned to is typed in manually using sceneToQuitTo
    /// </summary>
    private void ReturnToPreviousScene()
    {
        StartCoroutine(Quit());
    }

    /// <summary>
    /// Fades the scene out and loads the scene to quit to. 
    /// </summary>
    /// <returns></returns>
    IEnumerator Quit()
    {
        //Return time scale to 1 because the game should be unpaused
        Time.timeScale = 1;
        PauseMenu.SetActive(false);
        pauseInputs.DeactivateInput(); //prevent player from inputting anything
        sceneFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        isPaused = false; //game is not paused anymore
        SceneManager.LoadScene(sceneToQuitTo);
    }
}
