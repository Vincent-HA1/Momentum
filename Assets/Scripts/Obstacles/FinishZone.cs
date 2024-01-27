using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.Playables;

public class FinishZone : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private MeshRenderer starMesh;
    [SerializeField] private Material clearedStageMaterial;
    [SerializeField] private GameObject idleEffect;
    
    private PlayableDirector pd;
    /// <summary>
    /// Run when the player enters the finish zone collider. Checks if the stage should end
    /// </summary>
    public event Action EnterFinishZone;

    private bool stageCleared = false;
    private void Start()
    {
        pd = GetComponent<PlayableDirector>();
        idleEffect.SetActive(false);
    }

    /// <summary>
    /// Handles collision with player
    /// When the player collides with the finish zone, invoke the event (to check if the stage should end)
    /// </summary>
    /// <param name="other">The collider this object is colliding with</param>
    private void OnTriggerEnter(Collider other)
    {
        print(other);
        if(other.tag=="Player")
        {
            EnterFinishZone?.Invoke();
            if (stageCleared)
            {
                pd.Play();
            }
        }
    }

    /// <summary>
    /// Turns on the effect for the finish zone star and sets the material to show the stage has been cleared
    /// </summary>
    public void ShowTheFinishZoneIsOpen()
    {
        idleEffect.SetActive(true);
        starMesh.material = clearedStageMaterial;
        stageCleared = true;
    }
}
