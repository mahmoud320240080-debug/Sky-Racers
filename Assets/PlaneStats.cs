using UnityEngine;

[CreateAssetMenu(fileName = "PlaneStats", menuName = "SkyRacers/Plane Stats")]
public class PlaneStats : ScriptableObject
{
    public string planeName = "Basic";
    public float speed = 30f;
    public float acceleration = 10f;
    public float handling = 60f;
}
