using System.Collections.Generic;
using System;
using UnityEngine;


public class RaycastSensor : MonoBehaviour
{
    public bool isInDebugMode = false;

    public float castLength = 1f;
    public LayerMask layermask;
    public LayerMask groundMask;
    public LayerMask NonClimbBarMask;
    public LayerMask LadderMask;
    public LayerMask SneakBarMask;
    public LayerMask HangBarMask;
    public LayerMask ClimbBarMask;
    public LayerMask ClimbBarVerticalMask;

    [Range(0f,1f)] public float GroundRaycastOffest = 0.5f;
    public bool Ground;
    public float GroundDistance;
    RaycastHit GroundHit1;
    RaycastHit GroundHit2;
    RaycastHit GroundHit3;

    public bool Ceiling;

    public bool Wall;
    public float wallCastLength;

    public bool vault;
    public float vaultHeight;
    public float vaultCastLength;

    public bool ledge;
    public float ledgeHeight;
    public float ledgeDistance;
    public float ledgeCastLength;

    public bool sneak;
    public bool hang;
    public bool climbBarUp;
    public bool climbBarDown;
    public bool climbBarVert;
    public bool ladder;

    public float SphereRadius = 0.25f;
    public float SphereCastLength = 1;
    public Vector3 sphereCentreLoc;
    public bool sphere;
    public bool capsule;
    public float CapRadius = 0.25f;
    public float CapCastLength = 1;
    public Vector3 TestVector;
    public Vector3 capCentreLoc;

    Vector3 origin = Vector3.zero;

    public Transform tr; //This determines the relative start for tr.foward / right / etc so if it is set to the root GameObject it will not turn with the character

    public enum CastDirection3D { Forward, Right, Up, Down, Left, Backward}
    public enum CastDirection2D { Forward, Up, Down, Backward }

    CastDirection3D castDirection3D;

    RaycastHit hitInfo;

    RaycastHit WallHit;
    RaycastHit SphereHit;
    RaycastHit CapsuleHit;
    RaycastHit VaultHit;
    RaycastHit ledgeWall;
    RaycastHit LedgeHitDown;
    RaycastHit LedgeHitForward;
    RaycastHit LadderHit;

    private void Awake()
    {
        
    }

    public RaycastSensor(Transform playerTransform)
    {
        if (tr == null)
            {
            tr = playerTransform;
        }
        
    }

    #region generic cast
    public bool HasDetectedHit() => hitInfo.collider != null;
    public float GetDistance() => hitInfo.distance;
    public Vector3 GetNormal() => GroundHit2.normal;
    public Vector3 GetPosition() => hitInfo.point;
    public Collider GetCollider() => hitInfo.collider;
    public Transform GetTransform() => hitInfo.transform;


    public void Cast()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);
        Vector3 worldDirection = GetCastDirection3D();

        //Debug.DrawRay(worldOrigin, worldDirection, Color.red, 0.1f);
        Physics.Raycast(worldOrigin, worldDirection, out hitInfo, castLength, layermask, QueryTriggerInteraction.Ignore);
        
    }

    public void sphereCast()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);
        Vector3 worldDirection = GetCastDirection3D();

        sphere = Physics.SphereCast(worldOrigin, SphereRadius, worldDirection, out SphereHit, SphereCastLength, layermask, QueryTriggerInteraction.Ignore);
        sphereCentreLoc = worldOrigin + (worldDirection * SphereCastLength);

        capsule = Physics.CapsuleCast(worldOrigin, (worldOrigin + TestVector), CapRadius, worldDirection, out CapsuleHit, CapCastLength, layermask, QueryTriggerInteraction.Ignore);
        capCentreLoc = worldOrigin + (worldDirection * CapCastLength);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(sphereCentreLoc, SphereRadius);
        Gizmos.color = Color.red;
        if (climbBarDown)
        {
            Gizmos.DrawWireSphere(SphereHit.point, SphereRadius);
        }
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(capCentreLoc, CapRadius);
        Gizmos.DrawWireSphere((capCentreLoc + TestVector), CapRadius);
        Gizmos.color = Color.black;
        if (capsule)
        {
            Gizmos.DrawWireSphere(CapsuleHit.point, SphereRadius);

        }

    }

    #endregion


    #region ground cheeck hits


    public bool CastGround()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);        

        Vector3 _front = new Vector3(0, 0, GroundRaycastOffest);
        Vector3 _back = new Vector3(0, 0, -GroundRaycastOffest);
        Vector3 _direction = -tr.up;

        _front += worldOrigin;
        _back += worldOrigin;



        bool detectHitMiddle = false;
        bool detectHitFront = false;
        bool detectHitBack = false;


         detectHitMiddle = Physics.Raycast(worldOrigin, _direction, out GroundHit1, castLength, groundMask, QueryTriggerInteraction.Ignore);
        //Debug.DrawRay(worldOrigin, _direction, Color.red, 0.1f);
        detectHitFront = Physics.Raycast(_front, _direction, out GroundHit2, castLength, groundMask, QueryTriggerInteraction.Ignore);
        //Debug.DrawRay(_front, _direction, Color.red, 0.1f);
        detectHitBack = Physics.Raycast(_back, _direction, out GroundHit3, castLength, groundMask, QueryTriggerInteraction.Ignore);
        //Debug.DrawRay(_back, _direction, Color.red, 0.1f);

        Ground = detectHitBack || detectHitMiddle || detectHitFront;

        
        if (detectHitFront)
        {
            GroundDistance = GroundHit2.distance;
        }
        else if (detectHitBack)
        {
            GroundDistance = GroundHit3.distance;
        }
        else
        {
            GroundDistance = GroundHit1.distance;
        }
        

        return Ground;
    }

    
    #endregion

    #region ceiling cheeck hits
    public bool CastCeiling()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);

        Vector3 _front = new Vector3(0, 0, GroundRaycastOffest);
        Vector3 _back = new Vector3(0, 0, -GroundRaycastOffest);
        Vector3 _direction = tr.up;

        _front += worldOrigin;
        _back += worldOrigin;

        
        RaycastHit _hitFront;
        RaycastHit _hitBack;

        bool _detectHitRight = false;
        bool _detectHitLeft = false;


        
        _detectHitRight = Physics.Raycast(_front, _direction, out _hitFront, castLength, groundMask, QueryTriggerInteraction.Ignore);
        Debug.DrawRay(_front, _direction, Color.green, 1f);
        _detectHitLeft = Physics.Raycast(_back, _direction, out _hitBack, castLength, groundMask, QueryTriggerInteraction.Ignore);
        Debug.DrawRay(_back, _direction, Color.green, 1f);

        Ceiling = _detectHitLeft ||  _detectHitRight;



        return Ceiling;
    }
    #endregion

    #region wall cheeck hits 
    public bool CastWall()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);
        Vector3 worldDirection = GetCastDirection3D();

        //Debug.DrawRay(worldOrigin, worldDirection* wallCastLength, Color.blue, 0.1f);
        Wall = Physics.Raycast(worldOrigin, worldDirection, out WallHit, wallCastLength, groundMask, QueryTriggerInteraction.Ignore);
        return Wall;
    }
    #endregion

    #region vault cheeck hits
    public bool castVault()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin) - new Vector3(0f,vaultHeight, 0f);
        Vector3 worldDirection = GetCastDirection3D();

        //Debug.DrawRay(worldOrigin, worldDirection * vaultCastLength, Color.orange, 0.1f);
        vault = Physics.Raycast(worldOrigin, worldDirection, out VaultHit, vaultCastLength, layermask, QueryTriggerInteraction.Ignore);

        return vault;
    }
    #endregion

    #region ledge cheeck hits

    public bool CastLedgeRayForward()
    {
        Vector3 worldOrigin1 = tr.TransformPoint(origin) + new Vector3(0f, ledgeHeight, 0f);
        Vector3 worldOrigin2 = tr.TransformPoint(origin) + new Vector3(0f, ledgeHeight, ledgeDistance);
        Vector3 worldDirection = GetCastDirection3D();


        //ray 1 shoots forward and should see over the ledge
        //ray 2 shoots down 
        ledge = !Physics.Raycast(worldOrigin1, tr.forward, out LedgeHitForward, ledgeCastLength, layermask, QueryTriggerInteraction.Ignore)
        && Physics.Raycast(worldOrigin2, -tr.up, out LedgeHitDown, ledgeCastLength, layermask, QueryTriggerInteraction.Ignore);
        //Debug.DrawRay(worldOrigin1, tr.forward * ledgeCastLength, Color.orange, 0.1f);
        //Debug.DrawRay(worldOrigin2, -tr.up * ledgeCastLength, Color.orange, 0.1f);
        if (ledge)
        {
            //Debug.DrawLine(LedgeHit.point, Vector3.up);
            Debug.Log("Ledge found");
        }


        return ledge;
    }

    #endregion

    #region slope cheeck hits

    #endregion

    #region climbables cheeck hits (spheres?)

    public bool CastLadderForward()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);
        Vector3 worldDirection = GetCastDirection3D();

        //sphere = Physics.SphereCast(worldOrigin, SphereRadius, worldDirection, out SphereHit, SphereCastLength, LadderMask, QueryTriggerInteraction.Ignore);
        //sphereCentreLoc = worldOrigin + (worldDirection * SphereCastLength);


        
        ladder = Physics.Raycast(worldOrigin, worldDirection, out LadderHit, wallCastLength, LadderMask, QueryTriggerInteraction.Ignore);
        

        if (!ladder)
        {
            Debug.DrawRay(tr.localPosition, worldDirection, Color.red, 1f);
        }
        else
        {
            Debug.DrawRay(worldOrigin, worldDirection * wallCastLength, Color.blue, 10f);
            Debug.DrawRay(worldOrigin, -worldDirection * wallCastLength, Color.blue, 10f);
        }


        //capsule = Physics.CapsuleCast(worldOrigin, (worldOrigin + TestVector), CapRadius, worldDirection, out CapsuleHit, CapCastLength, LadderMask, QueryTriggerInteraction.Ignore);
        //capCentreLoc = worldOrigin + (worldDirection * CapCastLength);


        return ladder;
    }

    public bool CastClimbingBarUp()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);
        Vector3 worldDirection = GetCastDirection3D();

        climbBarUp = Physics.SphereCast(worldOrigin, SphereRadius, worldDirection, out SphereHit, SphereCastLength, ClimbBarMask, QueryTriggerInteraction.Ignore);
        sphereCentreLoc = worldOrigin + (worldDirection * SphereCastLength);

        //capsule = Physics.CapsuleCast(worldOrigin, (worldOrigin + TestVector), CapRadius, worldDirection, out CapsuleHit, CapCastLength, ClimbBarMask, QueryTriggerInteraction.Ignore);
        //capCentreLoc = worldOrigin + (worldDirection * CapCastLength);
        return climbBarUp;
    }

    public bool CastClimbingBarDown()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);
        Vector3 worldDirection = GetCastDirection3D();

        climbBarDown = Physics.SphereCast(worldOrigin, SphereRadius, worldDirection, out SphereHit, SphereCastLength, ClimbBarMask, QueryTriggerInteraction.Ignore);
        sphereCentreLoc = worldOrigin + (worldDirection * SphereCastLength);

        //capsule = Physics.CapsuleCast(worldOrigin, (worldOrigin + TestVector), CapRadius, worldDirection, out CapsuleHit, CapCastLength, ClimbBarMask, QueryTriggerInteraction.Ignore);
        //capCentreLoc = worldOrigin + (worldDirection * CapCastLength);
        return climbBarDown;
        
    }

    public bool CastSneakbarDown()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);
        Vector3 worldDirection = GetCastDirection3D();

        sneak = Physics.SphereCast(worldOrigin, SphereRadius, worldDirection, out SphereHit, SphereCastLength, SneakBarMask, QueryTriggerInteraction.Ignore);
        sphereCentreLoc = worldOrigin + (worldDirection * SphereCastLength);

        //capsule = Physics.CapsuleCast(worldOrigin, (worldOrigin + TestVector), CapRadius, worldDirection, out CapsuleHit, CapCastLength, ClimbBarMask, QueryTriggerInteraction.Ignore);
        //capCentreLoc = worldOrigin + (worldDirection * CapCastLength);
        return sneak;
    }

    public bool CastHangBarUp()
    {
        Vector3 worldOrigin = tr.TransformPoint(origin);
        Vector3 worldDirection = GetCastDirection3D();

        hang = Physics.SphereCast(worldOrigin, SphereRadius, worldDirection, out SphereHit, SphereCastLength, HangBarMask, QueryTriggerInteraction.Ignore);
        sphereCentreLoc = worldOrigin + (worldDirection * SphereCastLength);

        //capsule = Physics.CapsuleCast(worldOrigin, (worldOrigin + TestVector), CapRadius, worldDirection, out CapsuleHit, CapCastLength, ClimbBarMask, QueryTriggerInteraction.Ignore);
        //capCentreLoc = worldOrigin + (worldDirection * CapCastLength);
        return hang;
    }

    #endregion





    public void SetCastDirection3D(CastDirection3D direction3D) => castDirection3D = direction3D;
    public void SetCastOrigin(Vector3 pos) => origin = tr.InverseTransformPoint(pos);

    Vector3 GetCastDirection3D()
    {
        return castDirection3D switch {
            CastDirection3D.Forward => tr.forward,
            CastDirection3D.Right => tr.right,
            CastDirection3D.Up => tr.up,
            CastDirection3D.Backward=> -tr.forward,
            CastDirection3D.Left => -tr.right,
            CastDirection3D.Down => -tr.up,
            _ => Vector3.one
        };
    }

    void Start()
    {
        
    }

    
    void Update()
    {
        
    }


    //    private void OnDrawGizmos()
    //{


    //    // Draw wire sphere outline
    //    Gizmos.color = Color.red;
    //    Gizmos.DrawWireSphere(GetPosition(), 0.25f);
    //}
}
