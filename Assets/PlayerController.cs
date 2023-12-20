using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float speed;
    private CharacterController playerController;
    private PlayerInput inputHandler;
    private Vector2 moveDir;
    // Start is called before the first frame update
    void Start()
    {
        InitialisePlayer();
    }
    /// <summary>
    /// Initialise the player and get the components of the player
    /// Also turn on the inputHandler
    /// </summary>
    private void InitialisePlayer()
    {
        playerController = GetComponent<CharacterController>();
        inputHandler = GetComponent<PlayerInput>();
        inputHandler.ActivateInput();
    }

    // Update is called once per frame
    void Update()
    {
        Move();
    }

    /// <summary>
    /// Moves the player using the character controller based on the move direction from the input
    /// </summary>
    private void Move()
    {
        Vector3 movement = new Vector3(moveDir.x, 0, moveDir.y);
        playerController.Move(movement * speed * Time.deltaTime);
    }

    /// <summary>
    /// Called from Input System
    /// Assigns the move Dir to the input from the player
    /// </summary>
    /// <param name="value"></param>
    void OnMove(InputValue value)
    {
        moveDir = value.Get<Vector2>();
    }

}
