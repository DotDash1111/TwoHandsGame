using UnityEngine;

public class FollowTransform : MonoBehaviour
{
    public Transform target;
    public bool followRotation = true;

    void LateUpdate()
    {
        if (target == null) return;

        transform.position = target.position;

        if (followRotation)
            transform.rotation = target.rotation;
    }
}
