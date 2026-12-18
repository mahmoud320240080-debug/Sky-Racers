using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;                           // الطيارة
    public Vector3 offset = new Vector3(0f, 4f, -10f); // مكان الكاميرا ورا الطيارة
    public float followSpeed = 5f;
    public float lookSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        // الكاميرا تمشي ورا الطيارة وفوقها
        Vector3 desiredPos = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);

        // الكاميرا تبص ناحية الطيارة
        Quaternion desiredRot = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, lookSpeed * Time.deltaTime);
    }
}