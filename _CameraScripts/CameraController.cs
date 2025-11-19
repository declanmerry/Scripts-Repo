using UnityEngine;
using Unity.Cinemachine;

public class CameraController : MonoBehaviour
{
    #region Fields

    public float lookInputX = 0;
    public float lookInputY = 0;

    public float currentXAngle;
    public float currentYAngle;

    [Range(-10f, 90f)] public float upperVerticalLimit = 35f;
    [Range(0f, 90f)] public float lowerVerticalLimit = 35f;

    [Range(0f, 90f)] public float cameraSpeed = 50f;
    public bool smoothCameraRoation;
    [Range(0f, 50f)] public float cameraSmoothingFactor = 25f;

    Transform tr;
    CinemachineCamera cam;
    [SerializeField] public PlayerInput input;

    #endregion

    public Vector3 GetUpDirection() => tr.up;
    public Vector3 GetForwardDirection() => tr.forward;


    private void Awake()
    {
        tr = transform;
        cam = GetComponentInChildren<CinemachineCamera>();

        currentXAngle = tr.localRotation.eulerAngles.x;
        currentYAngle = tr.localRotation.eulerAngles.y;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        RotateCamera(input.Look.x, input.Look.y);

        lookInputX = input.Look.x;
        lookInputY = input.Look.y;
    }

    public void RotateCamera(float horizontalInput, float verticalInput)
    {
        if (smoothCameraRoation)
        {
            horizontalInput = Mathf.Lerp(0, horizontalInput, Time.deltaTime * cameraSmoothingFactor);
            verticalInput = Mathf.Lerp(0, verticalInput, Time.deltaTime * cameraSmoothingFactor);
        }

        currentXAngle += verticalInput * cameraSpeed * Time.deltaTime;
        currentXAngle = Mathf.Clamp(currentXAngle, upperVerticalLimit, lowerVerticalLimit);

        //re-enable this for 3D cam movement
        //currentYAngle += horizontalInput * cameraSpeed * Time.deltaTime;

        

        tr.localRotation = Quaternion.Euler(0, currentYAngle, currentXAngle);
    }
}
