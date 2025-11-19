using UnityEngine;

public class TurnTowardsController : MonoBehaviour
{
    public AdvancedController controller;
    public float turnSpeed;

    Transform tr;
    float currentYrotation;
    [Range(0f,180f)] float fallOffAngle = 90f;

    private void Start()
    {
        tr = transform;

        currentYrotation = tr.localEulerAngles.y;
    }

    private void LateUpdate()
    {
        Vector3 velocity = Vector3.ProjectOnPlane(controller.GetMovementVelocity(), tr.parent.up);
        if (velocity.magnitude < 0.001f) return;

        float angleDifference = VectorMath.GetAngle(tr.forward, velocity.normalized, tr.parent.up);

        float step = Mathf.Sign(angleDifference) *
                     Mathf.InverseLerp(0f, fallOffAngle, Mathf.Abs(angleDifference)) *
                     Time.deltaTime * turnSpeed;

        currentYrotation += Mathf.Abs(step) > Mathf.Abs(angleDifference) ? angleDifference : step;

        tr.localRotation = Quaternion.Euler(0f, currentYrotation, 0f);

    }
}
