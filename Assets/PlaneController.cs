using UnityEngine;
using UnityEngine.InputSystem;

public class PlaneController : MonoBehaviour
{
    public PlaneStats stats;
    public float currentSpeed = 0f;
    public float maxSpeed = 30f;
    public float acceleration = 10f;
    public float turnSpeed = 60f;
    public float pitchSpeed = 40f;
    public float maxPitch = 45f;
    public float maxBank = 35f;
    public float bankSmooth = 5f;

    [Header("Nitro")]
    public float nitroAmount = 100f;      // الشريط الحالي (Youssef هيقراه في الـ HUD)
    public float maxNitro = 100f;
    public float nitroDrain = 30f;        // بينقص كام في الثانية
    public float nitroRecharge = 10f;     // بيتعبّى كام في الثانية
    public float nitroMultiplier = 1.6f;  // السرعة القصوى بتتضرب في كام
    public bool isNitroActive = false;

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

        // النيتروا: Left Shift
        isNitroActive = k.leftShiftKey.isPressed && nitroAmount > 0f;
        if (isNitroActive)
            nitroAmount -= nitroDrain * Time.deltaTime;
        else
            nitroAmount += nitroRecharge * Time.deltaTime;
        nitroAmount = Mathf.Clamp(nitroAmount, 0f, maxNitro);

        // السرعة
        float throttle = (k.wKey.isPressed ? 1f : 0f) - (k.sKey.isPressed ? 1f : 0f);
        if (isNitroActive) throttle = 1f;

        float limit = isNitroActive ? maxSpeed * nitroMultiplier : maxSpeed;
        float accel = isNitroActive ? acceleration * 3f : acceleration;

        currentSpeed += throttle * accel * Time.deltaTime;
        if (currentSpeed > limit)
            currentSpeed = Mathf.MoveTowards(currentSpeed, limit, acceleration * 2f * Time.deltaTime);
        else
            currentSpeed = Mathf.Max(currentSpeed, 0f);

        // اللف
        float turn = (k.dKey.isPressed ? 1f : 0f) - (k.aKey.isPressed ? 1f : 0f);
        yaw += turn * turnSpeed * Time.deltaTime;

        // الصعود والنزول
        float pitchInput = (k.downArrowKey.isPressed ? 1f : 0f) - (k.upArrowKey.isPressed ? 1f : 0f);
        pitch += pitchInput * pitchSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

        // الميل
        float targetRoll = -turn * maxBank;
        roll = Mathf.Lerp(roll, targetRoll, bankSmooth * Time.deltaTime);

        transform.rotation = Quaternion.Euler(pitch, yaw, roll);
        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }

    // أرقام مؤقتة على الشاشة (Youssef هيعمل HUD حقيقي بعدين)
    void OnGUI()
    {
        GUI.skin.label.fontSize = 24;
        GUI.Label(new Rect(15, 10, 400, 35), "Speed: " + currentSpeed.ToString("F1"));
        GUI.Label(new Rect(15, 45, 400, 35), "Nitro: " + nitroAmount.ToString("F0"));
        if (isNitroActive)
            GUI.Label(new Rect(15, 80, 400, 35), "NITRO ON!");
    }
}