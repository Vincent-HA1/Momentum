using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem.UI;

public class PauseManager : MonoBehaviour
{
    [SerializeField] PlayerInputs playerInputs;
    [SerializeField] UIInputs uiInputs;
    [SerializeField] GameObject PauseMenu;
    [SerializeField] Animator sceneFadeAnimator;
    [SerializeField] Button ContinueButton;
    [SerializeField] Button QuitButton;
    [SerializeField] EventSystem eventSystem;
    [SerializeField] private string sceneToQuitTo;
    public static bool isPaused = false;

    // Start is called before the first frame update
    void Start()
    {
        PauseMenu.SetActive(false);
        ContinueButton.onClick.AddListener(UnPause);
        QuitButton.onClick.AddListener(ReturnToTitleScreen);
    }

    // Update is called once per frame
    void Update()
    {
        if (uiInputs.pausePressed||uiInputs.returnPressed)
        {
            if (isPaused)
            {
                UnPause();
            }
        }
        if((uiInputs.pausePressed||playerInputs.pausePressed) && !isPaused)
        {
            Pause();
        }
    }

    private void Pause()
    {
        Time.timeScale = 0;
        PauseMenu.SetActive(true);
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(ContinueButton.gameObject);
        isPaused = true;
    }

    private void UnPause()
    {
        PauseMenu.SetActive(false);
        isPaused = false;
        Time.timeScale = 1;
    }

    private void ReturnToTitleScreen()
    {
        StartCoroutine(Quit());
    }

    IEnumerator Quit()
    {
        sceneFadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(sceneToQuitTo);
    }
}
