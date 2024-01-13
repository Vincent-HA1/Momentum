using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerEffectsManager : MonoBehaviour
{
    [Header("Effect References")]
    [SerializeField] private GameObject PlayerTeleportEffect;
    [SerializeField] private GameObject PlayerDeathEffect;

    private MeshRenderer meshRenderer;
    private PlayerController playerController;
    // Start is called before the first frame update
    void Start()
    {
        GetReferences();
    }

    /// <summary>
    /// Gets some components off of the player game object
    /// </summary>
    private void GetReferences()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        playerController = GetComponent<PlayerController>();
    }

    /// <summary>
    /// Turns on the teleport effect
    /// </summary>
    public void ActivateTeleportEffect()
    {
        PlayerTeleportEffect.SetActive(true);
    }

    /// <summary>
    /// Turns off the teleport effect
    /// </summary>
    public void DeactivateTeleportEffect()
    {
        PlayerTeleportEffect.SetActive(false);
    }

    /// <summary>
    /// Turns on the death effect, and disables the mesh renderer and the player controller so the player disappears and cannot move (while the death effect is playing)
    /// </summary>
    public void RunDeathEffect()
    {
        meshRenderer.enabled = false;
        playerController.enabled = false;
        PlayerDeathEffect.SetActive(true);
    }
}
