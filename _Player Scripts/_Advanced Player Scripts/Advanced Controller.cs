using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class AdvancedController : MonoBehaviour
{
    #region Fields
    [Header("Debug Fields")]
    public string State;
    public float dbgInputX;
    public float dbgMovementX;
    public float dbgInputY;    
    public float dbgMovementY;
    public Vector3 dbgDirection;
    public Vector3 dbgMovement;
    public Vector3 dbgVelocity;
    public Vector3 PlayerVelocity;
    public Vector3 PlayerFriction;
    public bool MoveRight = false;


    [Header("Componenets")]
    public PlayerInput input;

    Transform tr;
    PlayerMover mover;
    StateController stateMachine;
    StateController.ControllerState playerState;
    
    //CeilingDetector ceilingDetector;

    [Header("Jump Variables")]
    public bool jumpKeyIsPressed;    // Tracks whether the jump key is currently being held down by the player
    public bool jumpKeyWasPressed;   // Indicates if the jump key was pressed since the last reset, used to detect jump initiation
    public bool jumpKeyWasLetGo;     // Indicates if the jump key was released since it was last pressed, used to detect when to stop jumping
    public bool jumpInputIsLocked;   // Prevents jump initiation when true, used to ensure only one jump action per press
    public bool ButtonJmp;
    public bool StateJump;

    public float jumpSpeed = 10f;
    public float jumpDuration = 0.2f;
    public float jumpMaxHeight = 2f;
    public float garavityMultiplie = 3f;
    public float jumpVelocity;
    public float jumpInputTimer;
    public float coyoteTimer;


    public bool wallJump;
    public float wallJumpControlTimer;
    public bool wallRun = false;
    public bool canWallRun = true;
    public float wallRunTimer = 0;
    public float wallRunDelay;
    public float wallRunSpeed = 6f;

    public bool ladderSlide = false; //just used to full speed slide down a ladder
    public float ladderSlideSpeed = 12f;

    [Header("Movement Variables")]
    public float movementSpeed = 7f;
    public float sprintSpeed = 15;
    public bool sprintKeyIsPressed;
    public float airControlRate = 2f;

    public float hangSpeed = 1f;
    public float sneakSpeed = 1f;
    public float ladderSpeed = 5f;
    public float climbingBarSpeed = 1f;
    public float climbingBarVertSpeed = 5f;

    public float airFriction = 0.5f;
    public float groundFriction = 100f;
    public float barFriction = 100f;
    public float gravity = 30f;     //falling
    public float jumpGravity = 20f; //jumping or rising
    //public bool useLocalMomentum;
    public float slideGravity = 50f;
    public float slopeLimit = 40f;
    //todo delete debugs
    public float groundSlope;
    public bool steep;
    //todo delete end

    

    [Header("Inputs")]
    public Vector2 MoveInput;
    public Vector2 LookInput;
    public bool SprintInput;
    public bool JumpInput;


    //CountdownTimer jumpTimer;

    [SerializeField] Transform cameraTransform;

    Vector3 momentum, savedVelocity, savedMovementVelocity;

    //public event Action<Vector3> OnJump = delegate { };
    //public event Action<Vector3> OnLand = delegate { };

    #endregion
    //bool IsGrounded() => stateMachine.CurrentState is GroundedState or SlidingState;
    public Vector3 GetVelocity() => savedVelocity;
    public Vector3 GetMomentum() => momentum;//useLocalMomentum ? tr.localToWorldMatrix * momentum : momentum;
    public Vector3 GetMovementVelocity() => savedMovementVelocity;


    private void Awake()
    {
        tr = transform;
        mover = GetComponent<PlayerMover>();
        stateMachine = GetComponent<StateController>();

        //ceiling detector setup??
        //jumptimer 
        //statemachine
    }

    void SetupStateMachine()
    {

    }

    public bool IsRising() => VectorMath.GetDotProduct(GetMomentum(), tr.up) > 0f;
    public bool IsFalling() => VectorMath.GetDotProduct(GetMomentum(), tr.up) < 0f;
    public bool IsGroundTooSteep() => !mover.IsGrounded || Vector3.Angle(mover.GetGroundNormal(), tr.up) > slopeLimit;

    private void FixedUpdate()
    {        
        //todo delete debugs       
        groundSlope = Vector3.Angle(mover.GetGroundNormal(), tr.up);
        steep = IsGroundTooSteep();
        //todo delete end

        playerState = stateMachine.state;
        State = playerState.ToString();

        MoverChecks();

        
        HandleStateMomentum();
        //Debug.Log("After  HandleStateMomentum dbgMovement = " + momentum);
        HandleInput();


        //Vector3 velocity = stateMachine.CurrentState is GroundedState ? CalculateMovementVelocity() : Vector3.zero;

        //Vector3 velocity = mover.IsGrounded ? CalculateMovementVelocity() : Vector3.zero;
        //over riding the grounded check to figure out what this does
        Vector3 velocity = CalculateMovementVelocity();
        //Debug.Log("1 After  CalculateMovementVelocity dbgMovement = " + velocity);
        momentum = new Vector3(momentum.x, momentum.y, 0);//strip all Z momentum
        //Debug.Log("2 After  CalculateMovementVelocity dbgMovement = " + momentum);
        velocity += momentum;// useLocalMomentum ? tr.localToWorldMatrix * momentum : momentum;
        //Debug.Log("3 After  CalculateMovementVelocity dbgMovement = " + velocity);
        dbgVelocity = velocity;

        velocity = new Vector3(velocity.x, velocity.y, 0);//strip all Z velocity
        //Debug.Log("4 After  CalculateMovementVelocity dbgMovement = " + velocity);
        mover.SetExtendSensorRange(mover.IsGrounded && !JumpInput);
        //Debug.Log(" Final vel set = " + velocity);
        mover.SetVelocity(velocity);

        savedVelocity = velocity;
        savedMovementVelocity = CalculateMovementVelocity();

        
    }

    public void MoverChecks()
    {
        mover.CheckForGround();
        mover.CheckForCeiling();
        mover.CheckForWall();
        mover.CheckForLadder();
        mover.CheckForClimb();
        mover.CheckForVault();
        mover.CheckForLedge();
        mover.CheckForClimbDown();
        mover.CheckForClimbUp();
        mover.CheckForSneakBar();
        mover.CheckForHangBar();
    }

    void HandleStateMomentum()
    {//because this is state based should it be handled by the state controller or a state specific class? probably.
        //if (useLocalMomentum) momentum = tr.localToWorldMatrix * momentum;
        //Debug.Log(" start HandleStateMomentum dbgMovement = " + momentum);
        momentum = new Vector3(momentum.x, momentum.y, 0);//strip all Z momentum

        //Debug.Log(" start HandleStateMomentum dbgMovement = " + momentum);

        Vector3 verticalMomentum = VectorMath.ExtractDotVector(momentum, tr.up);
        Vector3 horizontalMomentum = momentum - verticalMomentum;        

        verticalMomentum -= tr.up * (gravity * Time.deltaTime);


        //clamping should be used to remove any 'extra' movement based on state
        //e.g ladders shouldn't let you go left or right
        //Debug.Log(" start Clamping  verticalMomentum = " + verticalMomentum);        
        verticalMomentum = VerticalVelocityClamping(verticalMomentum);
        //Debug.Log(" end Clamping  verticalMomentum = " + verticalMomentum);

        //Debug.Log(" start Clamping  horizontalMomentum = " + horizontalMomentum);
        horizontalMomentum = HorizontalVelocityClamping(horizontalMomentum);
        //Debug.Log(" end Clamping  horizontalMomentum = " + horizontalMomentum);

        momentum = new Vector3(horizontalMomentum.x, verticalMomentum.y, 0);

        if (!mover.IsGrounded)
        {
            AdjustHorizontalMomentum(ref horizontalMomentum, CalculateMovementVelocity());
        }

       
        //handle friction
        float friction = mover.IsGrounded ? groundFriction : airFriction;
        if (playerState == StateController.ControllerState.ClimbingBarHorizontalOn ||
            playerState == StateController.ControllerState.ClimbingBarHorizontalUnder ||
            playerState == StateController.ControllerState.SneakBarOn ||
            playerState == StateController.ControllerState.HangingBarUnder)
            friction = barFriction;

        horizontalMomentum = Vector3.MoveTowards(horizontalMomentum, Vector3.zero, friction * Time.deltaTime);

        momentum = horizontalMomentum + verticalMomentum;






        if (stateMachine.state is StateController.ControllerState.Sliding)
        {
            momentum = Vector3.ProjectOnPlane(momentum, mover.GetGroundNormal());
            if (VectorMath.GetDotProduct(momentum, tr.up) > 0f)
            {
                momentum = VectorMath.RemoveDotVector(momentum, tr.up);
            }

            Vector3 slideDirection = Vector3.ProjectOnPlane(-tr.up, mover.GetGroundNormal()).normalized;
            Debug.DrawRay(tr.localPosition, slideDirection, Color.green, 0.1f);
            momentum += slideDirection * (slideGravity * Time.deltaTime);
        }




        //if (useLocalMomentum) momentum = tr.worldToLocalMatrix * momentum;
        PlayerVelocity = momentum;
        //Debug.Log(" end HandleStateMomentum momentum = " + momentum);
    }

    Vector3 CalculateMovementVelocity()
    {
        //how fast should the current state move at & on what axis
        Vector3 _velDir = CalculateMovementDirection();
        Vector3 _movementVel = Vector3.zero; // CalculateMovementDirection();
        //this now contains the X & Y values from input


        //split out both factors and then only use what you need
        float _horizontalVel = _velDir.x;
        float _verticalVel = _velDir.y;

        //Debug.Log(" start CalculateMovementVelocity dbgMovement = " + _velDir);

        if (playerState == StateController.ControllerState.Grounded)//pull out the vertical control stuff for this state
        {
            return _velDir * (sprintKeyIsPressed ? sprintSpeed : movementSpeed); 
        }
        if (playerState == StateController.ControllerState.ClimbingBarHorizontalOn)
        {
            //Debug.Log("CalculateMovementVelocity() If statement ClimbingBarHorizontalOn");
            _horizontalVel = _horizontalVel * climbingBarSpeed;
            _movementVel += new Vector3(_horizontalVel, 0, 0);
            return _movementVel;
        }
        if (playerState == StateController.ControllerState.ClimbingBarHorizontalUnder)
        {
            //.Log("CalculateMovementVelocity() If Statement ClimbingBarHorizontalUnder");
            _horizontalVel = _horizontalVel * climbingBarSpeed;
            _movementVel += new Vector3(_horizontalVel, 0, 0);
            return _movementVel;
        }
        if (playerState == StateController.ControllerState.SneakBarOn)
        {
            //Debug.Log("CalculateMovementVelocity() If Statement Sneak bar On");
            _horizontalVel = _horizontalVel * climbingBarSpeed;
            _movementVel += new Vector3(_horizontalVel, 0, 0);
            return _movementVel;
        }
        if (playerState == StateController.ControllerState.HangingBarUnder)
        {
            //Debug.Log("CalculateMovementVelocity() If Statement Hang bar Under");
            _horizontalVel = _horizontalVel * climbingBarSpeed;
            _movementVel += new Vector3(_horizontalVel, 0, 0);
            return _movementVel;
        }
        if (playerState == StateController.ControllerState.Ladder)
        {
            Debug.Log("CalculateMovementVelocity() If Statement Ladder");
            _verticalVel = _verticalVel * ladderSpeed;
            _movementVel += new Vector3(0, _verticalVel, 0);
            return _movementVel;
        }





        //Debug.Log("CalculateMovementVelocity() is not accounting for current state " + playerState);
        //Debug.Log(" end CalculateMovementVelocity dbgMovement = " + _velDir);
        return _velDir;
    }
    

    Vector3 CalculateMovementDirection()
    {

        //Debug.Log(" start CalculateMovementDirection dbgMovement = " + dbgMovement);
        Vector3 direction = Vector3.zero;
        //todo - it is here, your movement slowness issues start here becuase which applies to what in this fkn lambda?
        //Vector3 direction = cameraTransform == null
        //    ? tr.right * MoveInput.x + tr.forward * MoveInput.y
        //    : Vector3.ProjectOnPlane(cameraTransform.right, tr.up).normalized * MoveInput.x
        //+ Vector3.ProjectOnPlane(cameraTransform.forward, tr.up).normalized * MoveInput.y;

        if (cameraTransform != null)
        {
            direction = Vector3.ProjectOnPlane(cameraTransform.right, tr.up).normalized * MoveInput.x
        + Vector3.ProjectOnPlane(cameraTransform.forward, tr.up).normalized * MoveInput.y;
        }

        direction = new Vector3(direction.x, direction.z, 0);

        dbgInputX = MoveInput.x;
        dbgInputY = MoveInput.y;        
        dbgMovement = direction.magnitude > 1f ? direction.normalized : direction;
        dbgDirection = direction;
        Debug.Log(" end CalculateMovementDirection dbgMovement = " + dbgMovement);

        return direction.magnitude > 1f ? direction.normalized : direction;


    }

    public Vector3 VerticalVelocityClamping(Vector3 _verticalMomentum)
    {
        //add a rising vs falling gravity speed
        //if (stateMachine.CurrentState is GroundedState && VectorMath.GetDotProduct(verticalMomentum, tr.up) < 0f)
        //{
        //    verticalMomentum = Vector3.zero;
        //}
        //grounded

        //this should be state based
        if (mover.IsGrounded || mover.ClimbingBarDown || mover.ClimbingBarUp || mover.HangBar || mover.SneakBar || mover.Ladder)
        {
            _verticalMomentum = Vector3.zero;
        }
        //wallrunning
        if (!mover.IsGrounded && mover.WallFront && (MoveInput.y > 0.4f))
        {
            Debug.Log("//wallrunning");
            _verticalMomentum = Vector3.up * wallRunSpeed;
        }
        //On Ledge
        if (playerState == StateController.ControllerState.HangingLedge)
        {
            _verticalMomentum = Vector3.zero;
        }


        
        return _verticalMomentum;
    }
    public Vector3 HorizontalVelocityClamping(Vector3 _horizontalMomentum)
    {
        //this isn't at all right for this 
        float _topSpeed = 30f;
        if (_horizontalMomentum.y > _topSpeed)
        {
            return new Vector3(0, _topSpeed, 0);
        }
        if (playerState == StateController.ControllerState.Ladder)
        {
            _horizontalMomentum = Vector3.zero;
        }
        return _horizontalMomentum;
    }

    void AdjustHorizontalMomentum(ref Vector3 horizontalMomentum, Vector3 movementVelocity)
    {
        if (horizontalMomentum.magnitude > movementSpeed)
        {
            if (VectorMath.GetDotProduct(movementVelocity, horizontalMomentum.normalized) > 0f)
            {
                movementVelocity = VectorMath.RemoveDotVector(movementVelocity, horizontalMomentum.normalized);
            }
            horizontalMomentum += movementVelocity * (Time.deltaTime * airControlRate * 0.25f);
        }
        else
        {
            horizontalMomentum += movementVelocity * (Time.deltaTime * airControlRate);
            horizontalMomentum = Vector3.ClampMagnitude(horizontalMomentum, movementSpeed);
        }
    }

    void HandleSliding(ref Vector3 horizontalMomentum)
    {
        Vector3 pointDownVector = Vector3.ProjectOnPlane(mover.GetGroundNormal(), tr.up).normalized;

        Vector3 movementVelocity = CalculateMovementVelocity();
        movementVelocity = VectorMath.RemoveDotVector(movementVelocity, pointDownVector);
        horizontalMomentum += movementVelocity * Time.fixedDeltaTime;
    }

    void HandleInput()
    {
        //confirm the current state of the buttons

        HandleJumpKeyState();
        HandleSprintKey();
        HandleDodgeKeyState();

        //check here for buttons pressed or combos
        //this should probably be filtered
        HandleJumpKeyInput();
        HandleShiftKeyInput();
        HandleDodgeKeyInput()
    }

    /* start here
     * these should all be pushed into a seperate class for this function
     */
    public void HandleJumpKeyState()
    {
        bool _currentState = JumpInput;

        //jumpKeyIsPressed 
        //jumpKeyWasPressed
        //jumpKeyWasLetGo
        //jumpInputIsLocked

        //if (!mover.IsGrounded)
        //{
        //    return;
        //}



        if (_currentState && !jumpKeyIsPressed)
        {
            jumpKeyIsPressed = true;
        }

        if (!_currentState && jumpKeyIsPressed)
        {
            jumpKeyWasPressed = true;
            jumpInputIsLocked = false;
            //STATEjump = false;
        }

        jumpKeyIsPressed = JumpInput;
        jumpKeyWasPressed = JumpInput;

    }

    public void HandleJumpKeyInput()
    {
        //This should be state based really
        //needs to check jump timer too



        //handle jumps, vaults/dodges, etc - buttonds
        if ((mover.IsGrounded) && jumpKeyIsPressed)
        {
            HandleJumping();
        }
        if (mover.WallFront && !mover.IsGrounded && jumpKeyIsPressed)
        {
            HandleWallJump();
        }
        if (mover.HangBar)
        {
            //climb 
        }
        if (mover.Ladder)
        {
            //jump off the ladder
        }
        if (mover.SneakBar)
        {
            //just jump I guess
        }
        if (mover.ClimbingBarForward)
        {
            //jump off
        }
    }

    
    public void HandleJumping()
    {
        Debug.Log(" start HandleJumping momentum = " + momentum);
        momentum = VectorMath.RemoveDotVector(momentum, tr.up);
        //momentum += tr.up * jumpSpeed;
        OnGroundContactLost();
        OnJumpStart();
        Debug.Log(" end HandleJumping momentum = " + momentum);
    }
    public void HandleWallJump()
    {        
        momentum = VectorMath.RemoveDotVector(momentum, tr.up);
        //momentum += tr.up * jumpSpeed;
        OnGroundContactLost();
        OnJumpStart();
    }
    public void HandleClimbingJump()
    {
        if ()
        return;
    }
    public void OnJumpStart()
    {
        //if (useLocalMomentum) momentum = tr.localToWorldMatrix * momentum;
        Debug.Log(" start OnJumpStart momentum = " + momentum);
        if (jumpKeyIsPressed)
        {
            momentum += tr.up * jumpSpeed;
        }
        
        //OnGroundContactLost();
        //jumpTimer.Start();
        jumpInputIsLocked = true;
        //OnJump.Invoke(momentum);
        Debug.Log(" end OnJumpStart momentum = " + momentum);
        //if (useLocalMomentum) momentum = tr.worldToLocalMatrix * momentum;
    }
    /* end here*/

    /* start here
     * these should all be pushed into a seperate class for this function
     */
    public void HandleSprintKey()
    {
        //this can't be right and the jump one be right
        sprintKeyIsPressed = SprintInput;
    }

    public void HandleShiftKeyInput()
    {
        return;
    }
    /* end here*/

    /* start here
     * these should all be pushed into a seperate class for this function
     */
    public void HandleDodgeKeyState()
    {
        return;
    }
    public void HandleDodgeKeyInput()
    {
        return;
    }
    /* end here*/

    public void OnGroundContactLost()
    {
        //if (useLocalMomentum) momentum = tr.localToWorldMatrix * momentum;
        Debug.Log(" start OnGroundContactLost momentum = " + momentum);
        mover.SetExtendSensorRange(false);
        Vector3 velocity = GetMovementVelocity();
        if (velocity.sqrMagnitude >= 0f && momentum.sqrMagnitude > 0f)
        {
            Vector3 projectedMomentum = Vector3.Project(momentum, velocity.normalized);
            float dot = VectorMath.GetDotProduct(projectedMomentum.normalized, velocity.normalized);

            if (projectedMomentum.sqrMagnitude >= velocity.sqrMagnitude && dot > 0f) velocity = Vector3.zero;
            else if (dot > 0f) velocity -= projectedMomentum;
        }
        momentum += velocity;
        Debug.Log(" end OnGroundContactLost momentum = " + momentum);
        //if (useLocalMomentum) momentum = tr.worldToLocalMatrix * momentum;
    }
    public void OnGroundContactRegained()
    {
        Vector3 collisionVelocity = momentum;// useLocalMomentum ? tr.localToWorldMatrix * momentum : momentum;
        

        //what this do?
        //OnLand.Invoke(collisionVelocity);
    }

}
