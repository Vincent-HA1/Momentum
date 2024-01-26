using UnityEngine;
using System.Collections;

public class TitleScreen : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIInputs uiInputs;
    [SerializeField] private GameObject TitleMenu;
    [SerializeField] private GameObject SaveSlots;
    [SerializeField] private SaveSlotManager saveSlotManager;

    private bool inTitleScreen = false;
    // Start is called before the first frame update
    void Start()
    {
        inTitleScreen = true; //In title screen to begin with
    }


    // Update is called once per frame
    void Update()
    {
        if (!saveSlotManager.promptOpen)
        {
            //If L is pressed (prompted in the title screen), show save files
            if (uiInputs.confirmPressed && inTitleScreen)
            {
                //open menu
                OpenSaveMenu();
            }
            //When back button pressed, go back to title screen
            if (uiInputs.returnPressed)
            {
                ReturnToTitleScreen();
            }
        }

    }


    /// <summary>
    /// Deactivates save Menu gameobject and enables title menu again
    /// </summary>
    private void ReturnToTitleScreen()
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
}
