using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    public Transform target;      // Drag the object you want to follow here in the Inspector
    public Vector3 offset = new Vector3(0, 5, -10);  // Offset from the target

    void LateUpdate()
    {
        if (target != null)
        {
            transform.position = target.position + offset;
        }
    }
}