using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMPro.TextMeshProUGUI scoreText;

    /// <summary>
    /// Sets the text of the GUI element using the score given
    /// </summary>
    /// <param name="score">The score of the player</param>
    public void SetScore(int score)
    {
        scoreText.text = "SCORE: " + score;
    }
}
