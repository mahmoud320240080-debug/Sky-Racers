using UnityEngine;
using UnityEngine.InputSystem;

public class PlaneController : MonoBehaviour
{
    public PlaneStats stats;
    public float currentSpeed = 0f;
    public float maxSpeed = 30f;
    public float acceleration = 10f;
    public float turnSpeed = 60f;
    public float pitchSpeed = 40f;   // سرعة الصعود والنزول
    public float maxPitch = 45f;     // أقصى زاوية صعود أو نزول
    public float maxBank = 35f;      // أقصى ميل في اللفات
    public float bankSmooth = 5f;    // نعومة الميل
    public float nitroAmount = 100f;

    float yaw, pitch, roll;

    void Start()
    {
        if (stats != null)
        {
            maxSpeed = stats.speed;
            acceleration = stats.acceleration;
            turnSpeed = stats.handling;
        }
        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        // W و S: السرعة
        float throttle = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
        currentSpeed += throttle * acceleration * Time.deltaTime;
        currentSpeed = Mathf.Clamp(currentSpeed, 0f, maxSpeed);

        // A و D: لف يمين وشمال
        float turn = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        yaw += turn * turnSpeed * Time.deltaTime;

        // سهم فوق وسهم تحت: الطيارة تعلى وتنزل
        float pitchInput = (k.downArrowKey.isPressed ? 1f : 0f) - (k.upArrowKey.isPressed ? 1f : 0f);
        pitch += pitchInput * pitchSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

        // الميل في اللفات (banking)
        float targetRoll = -turn * maxBank;
        roll = Mathf.Lerp(roll, targetRoll, bankSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Euler(pitch, yaw, roll);

        // الحركة للأمام
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }
}