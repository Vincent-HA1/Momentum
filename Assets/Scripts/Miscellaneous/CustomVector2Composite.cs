using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Composites;

/// <summary>
/// A custom composite class based on the Vector2Composite. Deals with the player holding two opposite directions at the same time. 
/// Instead of cancelling the directions out, it uses the most recent direction. E.g. when holding A, if you hold D, the player will go right instead of not moving.
/// </summary>

// Use InputBindingComposite<TValue> as a base class for a composite that returns
// values of type TValue.
// NOTE: It is possible to define a composite that returns different kinds of values
//       but doing so requires deriving directly from InputBindingComposite.
#if UNITY_EDITOR
[UnityEditor.InitializeOnLoad] // Automatically register in editor.
#endif
// Determine how GetBindingDisplayString() formats the composite by applying
// the  DisplayStringFormat attribute.
[DisplayStringFormat("{firstPart}+{secondPart}")]
public class CustomVector2Composite : InputBindingComposite<Vector2>
{
    // Each part binding is represented as a field of type int and annotated with
    // InputControlAttribute. Setting "layout" restricts the controls that
    // are made available for picking in the UI.
    //
    // On creation, the int value is set to an integer identifier for the binding
    // part. This identifier can read values from InputBindingCompositeContext.
    // See ReadValue() below.

    [InputControl(layout = "Button")]
    public int up = 0;
    [InputControl(layout = "Button")]
    public int down = 0;
    [InputControl(layout = "Button")]
    public int left = 0;
    [InputControl(layout = "Button")]
    public int right = 0;

    public Vector2Composite.Mode mode;


    // Any public field that is not annotated with InputControlAttribute is considered
    // a parameter of the composite. This can be set graphically in the UI and also
    // in the data (e.g. "custom(floatParameter=2.0)").
    private bool upPressedBefore;
    private bool downPressedBefore;
    private bool leftPressedBefore;
    private bool rightPressedBefore;
    private float upPressedTime;
    private float downPressedTime;
    private float leftPressedTime;
    private float rightPressedTime;

    /// <summary>
    /// This method computes the resulting input value of the composite based
    /// on the input from its part bindings.
    /// The extra functionality added is to compute the result for when two opposite directions are held. 
    /// The most recent direction is used when this is the case. E.g. if left is held then right is held, the final vector points right
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public override Vector2 ReadValue(ref InputBindingCompositeContext context)
    {
        var mode = this.mode;
        var upIsPressed = context.ReadValueAsButton(up);
        var downIsPressed = context.ReadValueAsButton(down);
        var rightIsPressed = context.ReadValueAsButton(right);
        var leftIsPressed = context.ReadValueAsButton(left);

        //here, we need to check if the opposites are pressed
        //if they are, we need to find the one that was pressed last time
        //store when a press happened

        if (upIsPressed && !upPressedBefore) upPressedTime = Time.time;
        if (downIsPressed && !downPressedBefore) downPressedTime = Time.time;
        if (leftIsPressed && !leftPressedBefore) leftPressedTime = Time.time;
        if (rightIsPressed && !rightPressedBefore) rightPressedTime = Time.time;

        //Set the bools to the pressed values of each key
        upPressedBefore = upIsPressed;
        downPressedBefore = downIsPressed;
        rightPressedBefore = rightIsPressed;
        leftPressedBefore = leftIsPressed;

        //Check if right and left are held. If they are, take the most recent one
        if (rightIsPressed && leftIsPressed)
        {
            if (rightPressedTime < leftPressedTime)
            {
                rightIsPressed = false;
            }
            else
            {
                leftIsPressed = false;
            }

        }
        //Check if up and left are down. If they are, take the most recent one
        if (downIsPressed && upIsPressed)
        {
            if (downPressedTime < upPressedTime)
            {
                downIsPressed = false;
            }
            else
            {
                upIsPressed = false;
            }
        }

        //Return the final vector based on the pressed bools
        return DpadControl.MakeDpadVector(upIsPressed, downIsPressed, leftIsPressed, rightIsPressed, mode == Vector2Composite.Mode.DigitalNormalized);
    }

    // This method computes the current actuation of the binding as a whole.
    public override float EvaluateMagnitude(ref InputBindingCompositeContext context)
    {
        // Compute normalized [0..1] magnitude value for current actuation level.
        var value = ReadValue(ref context);
        return value.magnitude;
    }

    static CustomVector2Composite()
    {
        // Can give custom name or use default (type name with "Composite" clipped off).
        // Same composite can be registered multiple times with different names to introduce
        // aliases.
        //
        // NOTE: Registering from the static constructor using InitializeOnLoad and
        //       RuntimeInitializeOnLoadMethod is only one way. You can register the
        //       composite from wherever it works best for you. Note, however, that
        //       the registration has to take place before the composite is first used
        //       in a binding. Also, for the composite to show in the editor, it has
        //       to be registered from code that runs in edit mode.
        InputSystem.RegisterBindingComposite<CustomVector2Composite>();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Init() { } // Trigger static constructor.
}