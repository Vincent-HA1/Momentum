using System.Collections;
using System.Linq;
using UnityEngine;

public class PickupManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIManager uiManager;
    /// <summary>
    /// Stores the total score of the player
    /// </summary>
    public int totalScore { get; private set; }

    private void Start()
    {
        StartCoroutine(InitialisePickups());
    }

    /// <summary>
    /// Coroutine that sets up all the pickups that are under this object
    /// Subscribes the add to score function to the pickup's event
    /// </summary>
    /// <returns></returns>
    private IEnumerator InitialisePickups()
    {
        yield return null;
        foreach(Pickup pickup in transform.GetComponentsInChildren<Pickup>().ToList())
        {
            pickup.OnPickUp += AddToScore;
        }
    }

    /// <summary>
    /// Adds the pickup's score to the total score
    /// Update the GUI score text
    /// </summary>
    /// <param name="pickup">The pickup that has been picked up</param>
    void AddToScore(Pickup pickup)
    {
        totalScore += pickup.ScoreValue;
        uiManager.SetScore(totalScore);
    }
}
