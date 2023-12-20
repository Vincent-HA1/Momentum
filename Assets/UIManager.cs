using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;
    [SerializeField] private TMPro.TextMeshProUGUI endLevelText;

    private void Start()
    {
        InitialiseUI();
    }

    /// <summary>
    /// Initialise the UI. 
    /// We set the endLevel text gameobject to be inactive at the start of the level
    /// </summary>
    void InitialiseUI()
    {
        endLevelText.gameObject.SetActive(false);
    }

    /// <summary>
    /// Sets the text of the GUI element using the score given
    /// </summary>
    /// <param name="score">The score of the player</param>
    public void SetScore(int score)
    {
        scoreText.text = "SCORE: " + score;
    }

    /// <summary>
    /// Activates the endLevel text to indicate the level is over
    /// </summary>
    public void ShowEndLevelText()
    {
        endLevelText.gameObject.SetActive(true);
    }
}
