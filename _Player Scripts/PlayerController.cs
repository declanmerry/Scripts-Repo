using UnityEngine;
using UnityEngine.Events;
using Unity.Cinemachine;

public class PlayerController : MonoBehaviour
{
    #region Fileds
    [Header("Debug Variables")]
    public bool usingcharacterController = true;


    [Header("Movement Parameters")]
    public float MaxSpeed => SprintInput ? SprintSpeed : NormalSpeed;
    public float Acceleration = 15f;

    public float NormalSpeed = 8f;
    public float SprintSpeed = 16f;

    [Space(15)]
    [Tooltip("Jump Height")]
    [SerializeField] float JumpHeight = 3f;
    [SerializeField] float JumpCount = 0f;
    [SerializeField] bool CanDblHJump = true;

    public bool Sprinting
    {
        get
        {
            return SprintInput && CurrentSpeed > 0.01f;
        }
    }

    [Header("Physics Parameters")]
    public float GravityScale = 20f;
    public Vector3 CurrentVelocity;
    public float CurrentSpeed;

    public float VerticalVeloity;
    public Vector3 FullVelocity;

    //public bool IsGrounded => characterController.isGrounded;
    public bool WasGrounded = false;

    [Header("Looking Parameters")]
    public Vector2 LookSensitivity = new Vector2(0.1f, 0.1f);
    public float PitchLimit = 85f;
    public float currentPitch = 0f;
    public float CurrentPitch
    {
        get => currentPitch;
        set
        {
            currentPitch = Mathf.Clamp(value, -PitchLimit, PitchLimit);
        }
    }

    [Header("Camera Parameters")]
    [SerializeField] float CameraNormalFOV = 60f;
    [SerializeField] float CameraSprintFOV = 80f;
    [SerializeField] float CameraFOVSmoothing = 1f;
    float TargetCameraFOV
    {
        get
        {
            return (Sprinting && CurrentSpeed > NormalSpeed) ? CameraSprintFOV : CameraNormalFOV;
        }
    }



    [Header("Inputs")]
    public Vector2 MoveInput;
    public Vector2 LookInput;
    public bool SprintInput;

    [SerializeField] CharacterController characterController;
    [SerializeField] CinemachineCamera FPCam;


    //declan sensor
    [Header("Sensor Settings:")]
    [Header("Collider Settings:")]
    [Range(0f, 1f)] [SerializeField] public float stetpHeightRatio = 0.25f;
    [SerializeField] CapsuleCollider playerCollider;
    [SerializeField] float colliderHeight = 2f;
    //[SerializeField] float colliderThickness = 1f;
    [SerializeField] Vector3 colliderOffset = Vector3.zero;

    public Rigidbody rb;
    public Transform tr;
    public CapsuleCollider col;
    public RaycastSensor sensor;

    public bool IsGrounded;
    public bool objectInFront;
    float baseSensorRange;
    Vector3 currentGroundAdjustmentVelocity; // Velocity to adjust player position to maintain ground contact
    int currentLayer;


    [SerializeField] bool isInDebugMode;
    //bool isUsingExtendedSensorRange = true; // Use extended range for smoother ground transitions
    //declan sensor


    [Header("Events")]
    public UnityEvent Landed;

    #endregion

    #region Unity Methods

    private void OnValidate()
    {
        if (characterController == null)
        {
            characterController = GetComponent<CharacterController>();
        }
    }

    void Setup()
    {
        
        //Component setup
        //rb = GetComponentInChildren<Rigidbody>();
        //sensor setup
        playerCollider = GetComponentInChildren<CapsuleCollider>();
        colliderHeight = playerCollider.height;
        RecalcibrateSensor();
    }

    private void FixedUpdate()
    {
        //declan sensor
        CheckForGround();
        //CheckForward();
        BlastRays();
        //declan sensor

        MoveUpdate();
        LookUpdate();
        CameraUpdate();

        if (!WasGrounded && IsGrounded)
        {
            Landed?.Invoke();
            JumpCount = 0;
        }
        WasGrounded = IsGrounded;

    }
    #endregion

    #region Sensor Methods
    public void CheckForGround()
    {
        if (currentLayer != gameObject.layer)
        {
            RecalculateSensorLayerMask();
        }

        currentGroundAdjustmentVelocity = Vector3.zero;
        //sensor.castLength = isUsingExtendedSensorRange
        //    ? baseSensorRange + colliderHeight * tr.localScale.x * stetpHeightRatio
        //    : baseSensorRange;

        //Calculate and set sensor length;
        float _length = 0f;
        _length += (colliderHeight * (1f - 0.25f)) * 0.5f;
        _length += colliderHeight * 0.25f;
        baseSensorRange = _length * (1f + 0.001f) * tr.localScale.x;
        sensor.castLength = _length * tr.localScale.x;

        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Down);
        sensor.Cast();

        IsGrounded = sensor.HasDetectedHit();

        //float distance = sensor.GetDistance();
        float distance = sensor.GroundDistance;
        float upperLimit = colliderHeight * tr.localScale.x * (1f - stetpHeightRatio) * 0.5f;
        float middle = upperLimit + colliderHeight * tr.localScale.x * stetpHeightRatio;
        float distanceToGo = middle - distance;

        currentGroundAdjustmentVelocity = tr.up * (distanceToGo / Time.fixedDeltaTime);
    }

    public void CheckForward()
    {
        if (currentLayer != gameObject.layer)
        {
            RecalculateSensorLayerMask();
        }
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Forward);
        sensor.Cast();


        objectInFront = sensor.HasDetectedHit();

        float distance = sensor.GetDistance();
        float upperLimit = colliderHeight * tr.localScale.x * (1f - stetpHeightRatio) * 0.5f;
        float middle = upperLimit + colliderHeight * tr.localScale.x * stetpHeightRatio;
        float distanceToGo = middle - distance;
    }

    public void BlastRays()
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Up);
        sensor.Cast();
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Down);
        sensor.Cast();
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Left);
        sensor.Cast();
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Right);
        sensor.Cast();
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Forward);
        sensor.Cast();
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Backward);
        sensor.Cast();
    }

    void RecalculateSensorLayerMask()
    {
        int objectLayer = gameObject.layer;
        int layerMask = Physics.AllLayers;

        for (int i = 0; i < 32; i++)
        {
            if (Physics.GetIgnoreLayerCollision(objectLayer, i))
            {
                layerMask &= ~(1 << i);
            }
        }

        int ignoreRaycastLayer = LayerMask.NameToLayer("Ignore Raycast");
        layerMask &= ~(1 << ignoreRaycastLayer);

        sensor.layermask = layerMask;
        currentLayer = objectLayer;
    }

    void RecalcibrateSensor()
    {
        sensor ??= new RaycastSensor(tr);

        sensor.SetCastOrigin(col.bounds.center);
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Down);
        RecalculateSensorLayerMask();

        const float safetyDistanceFactor = 0.001f; //Small factor added to prevent clipping issues when the sensor range is calculated

        float length = colliderHeight * (1f - stetpHeightRatio) * 0.5f + colliderHeight * stetpHeightRatio;
        baseSensorRange = sensor.castLength;
        baseSensorRange = length * (1f + safetyDistanceFactor) * tr.localScale.x;
        sensor.castLength = length * tr.localScale.x;
    }

    #endregion

    #region Controller Methods
    void MoveUpdate()
    {
        Vector3 motion = transform.forward * MoveInput.y + transform.right * MoveInput.x;
        motion.y = 0f;
        motion.Normalize();

        if (motion.sqrMagnitude >= 0.01f)
        {
            CurrentVelocity = Vector3.MoveTowards(CurrentVelocity, motion * MaxSpeed, Acceleration * Time.deltaTime);
        }
        else
        {
            CurrentVelocity = Vector3.MoveTowards(CurrentVelocity, Vector3.zero, Acceleration * Time.deltaTime);
        }


        if (IsGrounded && VerticalVeloity <= 0.01f)
        {
            VerticalVeloity = -1f;
        }
        else
        {
            VerticalVeloity += Physics.gravity.y * 20f * Time.deltaTime;
        }


        
        FullVelocity = new Vector3(CurrentVelocity.x, VerticalVeloity, CurrentVelocity.z);




        if (usingcharacterController)
        {
            CollisionFlags flags = characterController.Move(FullVelocity * Time.deltaTime);
            if ((flags & CollisionFlags.Above) != 0 && VerticalVeloity > 0.01f)
            {
                VerticalVeloity = 0f;
            }
        }
        else
        {
            //rb.linearVelocity = (FullVelocity);
            rb.linearVelocity = new Vector3(0f,0f,10f);
        }
        

        

        //UPDATING SPEED
        CurrentSpeed = CurrentVelocity.magnitude;


    }

    public void TryJump()
    {
        if (!IsGrounded)
        {
            if (CanDblHJump && JumpCount < 2 && VerticalVeloity > 0.1f)
            {
                return;
            }

            //Add timer here
            if (!CanDblHJump || JumpCount > 1)
            {
                return;
            }
        }

        VerticalVeloity = Mathf.Sqrt(JumpHeight * -2f * Physics.gravity.y * GravityScale);
        JumpCount++;
    }

    void LookUpdate()
    {
        ClampPitch();
        //looking up and down
        Vector2 input = new Vector2(LookInput.x * LookSensitivity.x, LookInput.y * LookSensitivity.y);
        CurrentPitch -= input.y;

        FPCam.transform.localRotation = Quaternion.Euler(CurrentPitch, 0f, 0f);

        //looking left and right
        transform.Rotate(Vector3.up * input.x);
    }

    void ClampPitch()
    {
        //
    }

    void CameraUpdate()
    {
        float targetFOV = CameraNormalFOV;

        if (Sprinting)
        {
            float speedRatio = CurrentSpeed / SprintSpeed;
            targetFOV = Mathf.Lerp(CameraNormalFOV, CameraSprintFOV, speedRatio * Time.deltaTime);
        }

        FPCam.Lens.FieldOfView = Mathf.Lerp(FPCam.Lens.FieldOfView, targetFOV, CameraFOVSmoothing * Time.deltaTime);


    }
    #endregion

}