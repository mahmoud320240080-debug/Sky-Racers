using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4f, -10f);
    public float followSpeed = 5f;
    public float lookSpeed = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        // نتبع اتجاه الطيارة وزاوية صعودها، من غير الميل
        Quaternion flatRot = Quaternion.Euler(target.eulerAngles.x, target.eulerAngles.y, 0f);
        Vector3 desiredPos = target.position + flatRot * offset;
        transform.position = Vector3.Lerp(transform.position, desiredPos, followSpeed * Time.deltaTime);

        Quaternion desiredRot = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, lookSpeed * Time.deltaTime);
    }
}