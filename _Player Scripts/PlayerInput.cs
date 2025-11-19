using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [Header("Components")]
    //[SerializeField] PlayerController Controller;
    [SerializeField] AdvancedController Controller;
    public Vector2 Move;
    public Vector2 Look;

    #region Input Handling 

    void OnMove(InputValue value)
    {
        Controller.MoveInput = value.Get<Vector2>();
        Move = value.Get<Vector2>();
    }

    void OnLook(InputValue value)
    {
        //Controller.LookInput = value.Get<Vector2>();
        Look = value.Get<Vector2>();
    }

    void OnSprint(InputValue value)
    {
        Controller.SprintInput = value.isPressed;
    }
    void OnJump(InputValue value)
    {
            Controller.JumpInput = value.isPressed;
    }


    #endregion



    #region Unity Methods 

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void OnValidate()
    {
        //if (Controller == null) Controller = GetComponent<PlayerController>();
        if (Controller == null) Controller = GetComponent<AdvancedController>();
    }

    #endregion
}
