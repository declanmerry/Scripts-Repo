using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    #region Fields
    [Header("Collider Settings:")]
    [Range(0f, 1f)] [SerializeField] public float stepHeightRatio = 0.25f;
    [SerializeField] CapsuleCollider playerCollider;
    [SerializeField] float colliderHeight = 2f;
    [SerializeField] float colliderThickness = 1f;
    [SerializeField] Vector3 colliderOffset = Vector3.zero;

    public Rigidbody rb;
    public Transform tr;
    public CapsuleCollider col;
    public float col_height;
    public float col_radius;
    public Vector3 col_centre;
    public RaycastSensor sensor;

    [Header("Ray Checks")]
    public bool IsGrounded;    
    public bool Ceiling;
    public bool WallFront;
    public bool WallBack;
    public bool Ledge;
    public bool Ladder;
    public bool ClimbingBarUp;
    public bool ClimbingBarDown;
    public bool ClimbingBarForward;
    public bool HangBar;
    public bool SneakBar;

    float baseSensorRange;
    Vector3 currentGroundAdjustmentVelocity; // Velocity to adjust player position to maintain ground contact
    int currentLayer;


    [SerializeField] bool isInDebugMode;
    public bool isUsingExtendedSensorRange = true; // Use extended range for smoother ground transitions


    #endregion

    
    //GetNormal here is the slope problem - only returns 1 normal and isn't really a slope check
    //TODO return any normal on a slope before normal on a flat
    public Vector3 GetGroundNormal() => sensor.GetNormal();

    #region Unity Methods
    private void Awake()
    {
        Setup();
        RecalculateColliderSimensions();
    }

    private void OnValidate()
    {
        Setup();
        RecalculateColliderSimensions();
    }

    void Setup()
    {
        tr = transform;
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();

        rb.freezeRotation = true;
        rb.useGravity = false;
    }

    #endregion


    #region Checks

    public void CheckForGround()
    {

        if (currentLayer != gameObject.layer)
        {
            RecalculateSensorLayerMask();
        }

        currentGroundAdjustmentVelocity = Vector3.zero;
        sensor.castLength = isUsingExtendedSensorRange
            ? baseSensorRange + colliderHeight * tr.localScale.x * stepHeightRatio
            : baseSensorRange;

        //sensor.Cast();
        //IsGrounded = sensor.HasDetectedHit();

        
        IsGrounded = sensor.CastGround();
        if (!IsGrounded) return;

        //float distance = sensor.GetDistance();
        float distance = sensor.GroundDistance;
        float upperLimit = colliderHeight * tr.localScale.x * (1f - stepHeightRatio) * 0.5f;
        float middle = upperLimit + colliderHeight * tr.localScale.x * stepHeightRatio;
        float distanceToGo = middle - distance;
        //I think this is the part where you can pull in the current ground objects velocity
        currentGroundAdjustmentVelocity = tr.up * (distanceToGo / Time.fixedDeltaTime);
    }

    //check for ceiling
    public void CheckForCeiling()
    {
        Ceiling = sensor.CastCeiling();
    }

    //check for walls
  

    public void CheckForWall()
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Forward);
        WallFront = sensor.CastWall();
        if (WallFront)
        {
            //Debug.Log("WallFront = true");
        }
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Backward);
        WallBack = sensor.CastWall();
        if (WallBack)
        {
            //Debug.Log("WallBack = true");
        }
    }

    public void CheckForLedge()
    {        
        Ledge = sensor.CastLedgeRayForward();     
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

    public void CheckForClimb()
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Forward);
        sensor.sphereCast();
    }

    public void CheckForLadder() 
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Forward);
        Ladder = sensor.CastLadderForward();
    }

    public void CheckForClimbUp()
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Up);
        ClimbingBarUp = sensor.CastClimbingBarUp();
    }

    public void CheckForClimbDown()
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Down);
        ClimbingBarDown = sensor.CastClimbingBarDown();
    }

    public void CheckForHangBar()
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Up);
        HangBar = sensor.CastHangBarUp();
    }

    public void CheckForSneakBar()
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Down);
        SneakBar = sensor.CastSneakbarDown();
    }

    public void CheckForVault()
    {
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Forward);
        bool _vault = sensor.castVault();
    }
    #endregion

    public void SetVelocity(Vector3 velocity) => rb.linearVelocity = velocity + currentGroundAdjustmentVelocity;

    public void SetExtendSensorRange(bool isExtended) => isUsingExtendedSensorRange = isExtended;

    #region Recalculate
    public void RecalculateSensor()
    {
        sensor ??= new RaycastSensor(tr);

        sensor.SetCastOrigin(col.bounds.center);
        sensor.SetCastDirection3D(RaycastSensor.CastDirection3D.Down);
        //RecalculateSensorLayerMask();

        const float safetyDistanceFactor = 0.001f; // Small factor to prevent clipping when sensor range is calculated

        float length = (colliderHeight * (1f - stepHeightRatio)) * 0.5f + colliderHeight * stepHeightRatio;        
        baseSensorRange = length * (1f + safetyDistanceFactor) * tr.localScale.x;
        sensor.castLength = length * tr.localScale.x;
    }

    public void RecalculateColliderSimensions()
    {
        if (col == null)
        {
            Setup();
        }

        col.height = colliderHeight * (1f - stepHeightRatio);
        col.radius = colliderThickness / 2f;
        col.center = colliderOffset * colliderHeight + new Vector3(0f, stepHeightRatio * col.height / 2f, 0f);

        col_centre = col.center;
        col_radius = col.radius;
        col_height = col.height;

        if (col.height / 2f < col.radius)
        {
            col.radius = col.height / 2f;
        }

        RecalculateSensor();
    }

    public void RecalculateSensorLayerMask()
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


    #endregion

    
}
