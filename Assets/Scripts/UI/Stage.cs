using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class Stage : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Only assigned if this stage is a substage")]
    [SerializeField] private Stage parentStage;
    [Header("Attributes")]
    [Tooltip("The color the stage icon should go when it has been cleared")]
    [SerializeField] private Color clearedColor;

    /// <summary>
    /// What world this stage is on
    /// </summary>
    public int world;
    /// <summary>
    /// The name of the stage. It is set to the name of the scene this stage loads
    /// </summary>
    public string stageName { get; private set; }
    /// <summary>
    /// The actual scene that this stage loads. 
    /// </summary>
    public Object scene;

    /// <summary>
    /// Whether the player can enter this stage (i.e. they have cleared the stages before it).
    /// </summary>
    public bool isOpen { get; private set; } = false;

    private Button stageButton;
    // Start is called before the first frame update
    void Start()
    {
        InitialiseStage();
        EnableStage();
    }

    /// <summary>
    /// Gets the button from this gameobject (that is clicked to load the stage) and assigns the stage name variable to the name of the scene this stage will load
    /// </summary>
    private void InitialiseStage()
    {
        stageButton = GetComponent<Button>();
        stageName = scene.name;
    }

    /// <summary>
    /// Return the parent stage of this stage.
    /// The parent stage is the stage that needs to be cleared before this stage is unlocked (meaning this stage is a substage (optional)). 
    /// </summary>
    /// <returns>The name of the parent stage. Empty if there is no parent</returns>
    public string GetParentStage()
    {
        if (parentStage != null)
        {
            return parentStage.stageName;
        }
        return "";
    }
    
    /// <summary>
    /// Allow stage to be entered by the player (as well as be navigated to on the stage select menu)
    /// </summary>
    public void EnableStage()
    {
        stageButton.interactable = true;
        isOpen = true;
    }

    /// <summary>
    /// Show that the stage is cleared. Also enables it (to ensure that it can be navigated to), as obviously the player can go to a stage they've cleared
    /// </summary>
    public void ClearStage()
    {
        stageButton.image.color = clearedColor;
        EnableStage();
    }
    
}
