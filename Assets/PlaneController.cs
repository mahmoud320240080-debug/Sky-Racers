using UnityEngine;
using UnityEngine.InputSystem;

public class PlaneController : MonoBehaviour
{
    public PlaneStats stats;
    public float currentSpeed = 0f;
    public float maxSpeed = 30f;
    public float acceleration = 10f;
    public float turnSpeed = 60f;
    public float nitroAmount = 100f;

    void Start()
    {
        // لو في ملف إحصائيات، خد القيم منه
        if (stats != null)
        {
            maxSpeed = stats.speed;
            acceleration = stats.acceleration;
            turnSpeed = stats.handling;
        }
    }

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;

        float throttle = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
        currentSpeed += throttle * acceleration * Time.deltaTime;
        currentSpeed = Mathf.Clamp(currentSpeed, 0f, maxSpeed);

        float turn = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        transform.Rotate(0f, turn * turnSpeed * Time.deltaTime, 0f);

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }
}