using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 4f, -10f);
    public float followSpeed = 5f;
    public float lookSpeed = 8f;

    [Header("Intro")]
    public bool playIntro = true;
    public float introDuration = 3f;
    public Vector3 introOffset = new Vector3(6f, 3f, 14f); // in front of the plane, to the side

    float introTimer;
    bool introDone = true;
    PlaneController plane;

    void Start()
    {
        if (target == null) return;
        plane = target.GetComponent<PlaneController>();

        if (playIntro)
        {
            introDone = false;
            introTimer = 0f;
            if (plane != null) plane.canControl = false;
        }
    }

    Quaternion FlatRot()
    {
        // follow heading and pitch, ignore banking
        return Quaternion.Euler(target.eulerAngles.x, target.eulerAngles.y, 0f);
    }

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 followPos = target.position + FlatRot() * offset;

        if (!introDone)
        {
            introTimer += Time.deltaTime;
            float t = Mathf.Clamp01(introTimer / introDuration);
            float s = Mathf.SmoothStep(0f, 1f, t);

            Vector3 startPos = target.position + FlatRot() * introOffset;
            transform.position = Vector3.Lerp(startPos, followPos, s);
            transform.rotation = Quaternion.LookRotation(target.position - transform.position, Vector3.up);

            if (t >= 1f)
            {
                introDone = true;
                if (plane != null) plane.canControl = true;
            }
            return;
        }

        transform.position = Vector3.Lerp(transform.position, followPos, followSpeed * Time.deltaTime);
        Quaternion desiredRot = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRot, lookSpeed * Time.deltaTime);
    }
}
