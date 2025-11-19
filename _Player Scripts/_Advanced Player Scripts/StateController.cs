using UnityEngine;

public class StateController : MonoBehaviour
{

    public string FSCState;    
    public bool animationStateLock;

    Transform tr;

    public RaycastSensor sensor;
    public PlayerMover mover;
    public PlayerInput input;
    public AdvancedController controller;
    public Vector3 momentum;


    protected ControllerState currentControllerState = ControllerState.Falling;
    public ControllerState state;
    public enum ControllerState
    {
        Grounded,
        Sliding,
        Falling,
        Rising,
        Jumping,
        Turning,
        DodgeShort,
        DodgeLong,
        DodgeAir,
        HangingLedge,
        HangingWall,
        WallSliding,
        WallRunning,
        WallJumping,
        ClimbingUpFromHang,
        Attacking,
        StunnedGround,
        StunnedAir,
        Throwing,
        Catching, //?
        Charging, //?
        Ladder,
        LadderSlide, //?

        ClimbingBarHorizontalUnder,
        ClimbingBarHorizontalOn,
        ClimbingBarVerticalOn,
        HangingBarUnder,
        SneakBarOn,
        ClimbingPointUnder,
        ClimbingPointOn,
        Somersaulting,
        VaultShort,
        VaultLong
    }


    private void FixedUpdate()
    {
        FSCState = currentControllerState.ToString(); //momentumDirection

        //update any used variables
        momentum = controller.GetVelocity();

     


        //Determine controller state;
        if (!animationStateLock)
        {
            currentControllerState = DetermineControllerState();
        }


        state = currentControllerState;
    }

    public ControllerState DetermineControllerState()
    {             
        bool _Grounded = mover.IsGrounded;
        bool _Rising = (!_Grounded && controller.IsRising());
        bool _Falling = (!_Grounded && controller.IsFalling());
        
        bool _Sliding = (_Grounded && controller.IsGroundTooSteep());
        bool _Sprinting = (_Grounded && controller.SprintInput);
        bool _OnWallFront = mover.WallFront;
        bool _OnWallBack = mover.WallBack;
        bool _WallSlide = (_OnWallFront && _Falling);
        bool _WallJump = false;
        bool _WallRun = false;

        bool _OnLadder = mover.Ladder;
        bool _OnLedge = mover.Ledge;
        bool _OnClimbBarDown = (mover.ClimbingBarDown && !_Grounded);
        bool _OnClimbBarUp = (mover.ClimbingBarUp && !_Grounded);
        bool _OnClimbBarVert = false;
        bool _SneakBar = (mover.SneakBar && !_Grounded);
        bool _HangBar = (mover.HangBar && !_Grounded);


        //Grounded;
        if (currentControllerState == ControllerState.Grounded)
        {
            //declan debug adding here to catch state turn locks cus i'm lazy - should be done when the state switches
            //stateTurnLock = false;
            //declan debug end

            if (_Rising)
            {
                controller.OnGroundContactLost();
                return ControllerState.Rising;
            }
            if (_Falling)
            {
                return ControllerState.Falling;
            }
            if (!_Grounded)
            {
                //declan debugging
                //Debug.Log("catcher");
                //savedJumpVelocity = CalculateMovementDirection();
                //end of debugs
                controller.OnGroundContactLost();
                return ControllerState.Falling;

            }
            if (_Sliding)
            {
                return ControllerState.Sliding;
            }
            if (_OnLadder)
            {
                return ControllerState.Ladder;
            }
            if (_OnClimbBarDown)
            {
                return ControllerState.ClimbingBarHorizontalOn;
            }
            if (_OnClimbBarUp)
            {
                return ControllerState.ClimbingBarHorizontalUnder;
            }
            if (_SneakBar)
            {
                return ControllerState.SneakBarOn;
            }
            if (_HangBar)
            {
                return ControllerState.HangingBarUnder;
            }
            //if (_longDodge)
            //{
            //    return ControllerState.DodgeLong;
            //}
            //if (_CBVinFront)
            //{
            //    SnapToBarV();
            //    return ControllerState.ClimbingBarVerticalOn;
            //}
            //if (_CBVBelow)
            //{
            //    SnapDownToLadder();
            //    return ControllerState.ClimbingBarVerticalOn;
            //}
            return ControllerState.Grounded;
        }

        //jumping?

        //Rising;
        if (currentControllerState == ControllerState.Rising)
        {
            if (!_Rising)
            {
                if (_OnLedge)
                {
                    return ControllerState.HangingLedge;
                }
                if (_Falling)
                {
                    return ControllerState.Falling;
                }
                if (_Sliding)
                {
                    return ControllerState.Sliding;
                }
                if (_Grounded)
                {
                    //declan debugging
                    //Debug.Log("rise to fall");
                    //savedJumpVelocity = CalculateMovementDirection();
                    //end of debugs
                    //broke debugs cus it needs to have a switch to wallslide and I think thats causing the weird getting stuck-ness
                    //I was wrong - horizontal velocity != 0 while touching a wall caused that problem
                    return ControllerState.Grounded;
                }
                if (_OnLadder)
                {
                    return ControllerState.Ladder;
                }
                if (_OnClimbBarDown)
                {
                    return ControllerState.ClimbingBarHorizontalOn;
                }
                if (_OnClimbBarUp)
                {
                    return ControllerState.ClimbingBarHorizontalUnder;
                }
                if (_SneakBar)
                {
                    return ControllerState.SneakBarOn;
                }
                if (_HangBar)
                {
                    return ControllerState.HangingBarUnder;
                }
            }
            //If a ceiling detector has been attached to this gameobject, check for ceiling hits;
            //if (ceilingDetector != null)
            //{
            //    if (ceilingDetector.HitCeiling())
            //    {
            //        OnCeilingContact();
            //        return ControllerState.Falling;
            //    }
            //}
            //if (_hitCeiling)
            //{
            //    currentJumpStartTime = 0f;
            //    return ControllerState.Falling;
            //}
            //if (_onWall && _wallRun)
            //{
            //    Debug.Log("WALL RUN");
            //    StartWallRun();
            //    stateTurnLock = true;
            //    return ControllerState.WallRunning;
            //}
            //if (_onLedge && !ledgeDrop)
            //{
            //    return ControllerState.HangingLedge;
            //}
            //if (_onLedge && !ledgeDrop)
            //{
            //    return ControllerState.HangingLedge;
            //}
            //if (_underCBH)
            //{
            //    return ControllerState.ClimbingBarHorizontalUnder;
            //}
            //if (_underHBH)
            //{
            //    return ControllerState.HangingBarHorizontalUnder;
            //}
            //if (_CBVinFront)
            //{
            //    //declan debug start
            //    //need to disable turnlock and walljumplock when changing into a non-jump/rise/fall state
            //    wallJumpControlTimer = 0;
            //    wallJumped = false;
            //    turnLockTimer = 0;
            //    turnLock = false;
            //    airTurnLock = false;
            //    airVelocityLock = false;
            //    airVelocityTimer = 0;
            //    //declan debug end
            //    return ControllerState.ClimbingBarVerticalOn;
            //}
            //if (_underCP)
            //{
            //    return ControllerState.ClimbingPointUnder;
            //}
            //if (_onCP)
            //{
            //    return ControllerState.ClimbingPointOn;
            //}
            return ControllerState.Rising;
        }

        //Falling;
        if (currentControllerState == ControllerState.Falling)
        {
            //declan debug adding here to catch state turn locks cus i'm lazy - should be done when the state switches
            //stateTurnLock = false;
            //declan debug end
            if (_OnLedge)
            {
                return ControllerState.HangingLedge;
            }
            if (_Rising)
            {
                return ControllerState.Rising;
            }
            if (_OnLadder)
            {
                return ControllerState.Ladder;
            }
            if (_OnClimbBarDown)
            {
                return ControllerState.ClimbingBarHorizontalOn;
            }
            if (_OnClimbBarUp)
            {
                return ControllerState.ClimbingBarHorizontalUnder;
            }
            if (_SneakBar)
            {
                return ControllerState.SneakBarOn;
            }
            if (_HangBar)
            {
                return ControllerState.HangingBarUnder;
            }
            if (_Grounded && !_Sliding)
            {
                controller.OnGroundContactRegained();
                return ControllerState.Grounded;
            }
            if (_Sliding)
            {
                controller.OnGroundContactRegained();
                return ControllerState.Sliding;
            }
            //if (!_drop)
            //{
            //    if (_underCBH)
            //    {
            //        return ControllerState.ClimbingBarHorizontalUnder;
            //    }
            //    if (_underHBH)
            //    {
            //        return ControllerState.HangingBarHorizontalUnder;
            //    }
            //    if (_underCP)
            //    {
            //        return ControllerState.ClimbingPointUnder;
            //    }
            //    if (_onCP)
            //    {
            //        return ControllerState.ClimbingPointOn;
            //    }
            //}
            //if (_onCBH)
            //{
            //    return ControllerState.ClimbingBarHorizontalOn;
            //}
            //if (_CBVinFront)
            //{
            //    //declan debug start
            //    //need to disable turnlock and walljumplock when changing into a non-jump/rise/fall state
            //    wallJumpControlTimer = 0;
            //    wallJumped = false;
            //    turnLockTimer = 0;
            //    turnLock = false;
            //    airTurnLock = false;
            //    airVelocityLock = false;
            //    airVelocityTimer = 0;
            //    return ControllerState.ClimbingBarVerticalOn;
            //    //declan debug end
            //}            
            //if ((_onWall || _onWallLow) && !mover.IsGrounded() && !_onLedge)
            //{
            //    return ControllerState.WallSliding;
            //}
            //if (_onLedge && !ledgeDrop)
            //{
            //    return ControllerState.HangingLedge;
            //}

            return ControllerState.Falling;
        }

        //Sliding
        if (currentControllerState == ControllerState.Sliding)
        {
            if (_Grounded && !_Sliding)
            {
                return ControllerState.Grounded;
            }
            if (_Falling)
            {
                return ControllerState.Falling;
            }
            if (_Rising)
            {
                return ControllerState.Rising;
            }
            if (_OnClimbBarDown)
            {
                return ControllerState.ClimbingBarHorizontalOn;
            }
            if (_OnClimbBarUp)
            {
                return ControllerState.ClimbingBarHorizontalUnder;
            }
        }

        //Sprinting


        //On Ledge - jump off, drop, climb
        if (currentControllerState == ControllerState.HangingLedge)
        {
            if (!_OnLedge)
            {
                return ControllerState.Falling;
            }
            return ControllerState.HangingLedge;
        }

        //On Ladder
        if (currentControllerState == ControllerState.Ladder)
        {
            if (!_OnLadder)
            {
                if (_Rising)
                {
                    controller.OnGroundContactLost();
                    return ControllerState.Rising;
                }
                if (_Falling)
                {
                    return ControllerState.Falling;
                }
                if (_Grounded && !_Sliding)
                {
                    controller.OnGroundContactRegained();
                    return ControllerState.Grounded;
                }
                if (_Sliding)
                {
                    controller.OnGroundContactRegained();
                    return ControllerState.Sliding;
                }
            }

            return ControllerState.Ladder;
        }

        //On Horizontal Climbing Bar
        if (currentControllerState == ControllerState.ClimbingBarHorizontalOn)
        {
            if (!_OnClimbBarDown)
            {
                if (_Rising)
                {
                    controller.OnGroundContactLost();
                    return ControllerState.Rising;
                }
                if (_Falling)
                {
                    return ControllerState.Falling;
                }
                if (_Sliding)
                {
                    return ControllerState.Sliding;
                }
                if (_Grounded)
                {
                    //declan debugging
                    //Debug.Log("rise to fall");
                    //savedJumpVelocity = CalculateMovementDirection();
                    //end of debugs
                    //broke debugs cus it needs to have a switch to wallslide and I think thats causing the weird getting stuck-ness
                    //I was wrong - horizontal velocity != 0 while touching a wall caused that problem
                    return ControllerState.Grounded;
                }
                if (_OnClimbBarUp)
                {
                    return ControllerState.ClimbingBarHorizontalUnder;
                }
                if (_SneakBar)
                {
                    return ControllerState.SneakBarOn;
                }
                if (_HangBar)
                {
                    return ControllerState.HangingBarUnder;
                }
            }            
            return ControllerState.ClimbingBarHorizontalOn;
        }

        //Under Horizontal Climbing bar
        if (currentControllerState == ControllerState.ClimbingBarHorizontalUnder)
        {
            if (!_OnClimbBarUp)
            {
                if (_Rising)
                {
                    controller.OnGroundContactLost();
                    return ControllerState.Rising;
                }
                if (_Falling)
                {
                    return ControllerState.Falling;
                }
                if (_Sliding)
                {
                    return ControllerState.Sliding;
                }
                if (_Grounded)
                {
                    //declan debugging
                    //Debug.Log("rise to fall");
                    //savedJumpVelocity = CalculateMovementDirection();
                    //end of debugs
                    //broke debugs cus it needs to have a switch to wallslide and I think thats causing the weird getting stuck-ness
                    //I was wrong - horizontal velocity != 0 while touching a wall caused that problem
                    return ControllerState.Grounded;
                }
                if (_SneakBar)
                {
                    return ControllerState.SneakBarOn;
                }
                if (_HangBar)
                {
                    return ControllerState.HangingBarUnder;
                }
            }

            return ControllerState.ClimbingBarHorizontalUnder;
        }

        //on sneak bar
        if (currentControllerState == ControllerState.SneakBarOn)
        {
            if (!_SneakBar)
            {
                return ControllerState.Falling;
            }
            return ControllerState.SneakBarOn;
        }

        //under hang bar
        if (currentControllerState == ControllerState.HangingBarUnder)
        {
            if (!_HangBar)
            {
                return ControllerState.Falling;
            }
            return ControllerState.HangingBarUnder;
        }
            return ControllerState.Falling;
    }




    //Get current momentum;
    public Vector3 GetMomentum()
    {
        Vector3 _worldMomentum = momentum;
        //if (useLocalMomentum)
        //    _worldMomentum = tr.localToWorldMatrix * momentum;

        return _worldMomentum;
    }

}
