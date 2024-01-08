using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIInputs uiInputs;
    [SerializeField] private GameObject TitleMenu;
    [SerializeField] private GameObject SaveSlots;

    private bool inTitleScreen = false;
    // Start is called before the first frame update
    void Start()
    {
        inTitleScreen = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (uiInputs.confirmPressed && inTitleScreen)
        {
            //open menu
            OpenSaveMenu();
        }
        if (uiInputs.returnPressed)
        {
            CloseSaveMenu();
        }
    }

    /// <summary>
    /// Deactivates save Menu gameobject and enables title menu again
    /// </summary>
    private void CloseSaveMenu()
    {
        SaveSlots.SetActive(false);
        TitleMenu.SetActive(true);
        inTitleScreen = true;
    }

    /// <summary>
    /// Deactivates title Menu gameobject and opens the save slots
    /// </summary>
    private void OpenSaveMenu()
    {
        SaveSlots.SetActive(true);
        TitleMenu.SetActive(false);
        inTitleScreen = false;
    }

    /// <summary>
    /// Load the save slot selected (TODO)
    /// </summary>
    public void LoadSave()
    {
        SceneManager.LoadScene("Stage1");
    }
}
