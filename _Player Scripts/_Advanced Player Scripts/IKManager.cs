using UnityEngine;

public class IKManager : MonoBehaviour
{
    // enable & disable IK = return the distance and bosition for whichever

    public bool IK_Enabled = false;

    private void FixedUpdate()
    {
        if (!IK_Enabled)
        {
            return;
        }
    }
}
