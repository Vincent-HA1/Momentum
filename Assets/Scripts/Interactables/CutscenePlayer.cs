using UnityEngine;
using UnityEngine.Playables;

public class CutscenePlayer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInputs playerInputs;
    private PlayableDirector pd;

    private void Start()
    {
        pd = GetComponent<PlayableDirector>();
        pd.stopped += ReactivateInput;
    }

    /// <summary>
    /// Turn input back on for the player
    /// </summary>
    /// <param name="playableDirector">The playable director that has stopped</param>
    void ReactivateInput(PlayableDirector playableDirector)
    {
        playerInputs.EnableInput();
    }

    /// <summary>
    /// Handles collision with player
    /// When the player collides with the finish zone, invoke the event (to check if the stage should end)
    /// </summary>
    /// <param name="other">The collider this object is colliding with</param>
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerInputs.DeactivateInput();
            pd.Play();

        }
    }

}
