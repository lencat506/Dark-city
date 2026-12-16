
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Time")]
    [Range(0f, 24f)]
    public float timeOfDay = 8f;

    public float dayDurationMinutes = 20f;

    [Header("Lighting")]
    public Light sun;
    public Light moon;

    public Gradient skyColor;
    public Gradient ambientColor;

    [Header("Settings")]
    public float sunIntensity = 1.2f;
    public float moonIntensity = 0.25f;

    private void Update()
    {
        UpdateTime();
        UpdateLighting();
    }

    private void UpdateTime()
    {
        float dayLength = Mathf.Max(
            dayDurationMinutes * 60f,
            1f
        );

        timeOfDay +=
            Time.deltaTime * 24f / dayLength;

        if (timeOfDay >= 24f)
            timeOfDay -= 24f;
    }

    private void UpdateLighting()
    {
        float sunRotation = (timeOfDay / 24f) * 360f;

        if (sun != null)
        {
            sun.transform.rotation = Quaternion.Euler(
                sunRotation - 90f,
                170f,
                0f
            );

            float daylight = Mathf.Clamp01(
                Vector3.Dot(
                    sun.transform.forward,
                    Vector3.down
                ) * 2f
            );

            sun.intensity = daylight * sunIntensity;
            sun.enabled = daylight > 0.01f;
        }

        if (moon != null)
        {
            moon.transform.rotation = Quaternion.Euler(
                sunRotation + 90f,
                170f,
                0f
            );

            moon.intensity =
                (1f - GetDaylight()) * moonIntensity;
        }

        RenderSettings.ambientLight =
            ambientColor.Evaluate(timeOfDay / 24f);
    }

    private float GetDaylight()
    {
        if (sun == null)
            return 0f;

        return Mathf.Clamp01(
            Vector3.Dot(
                sun.transform.forward,
                Vector3.down
            ) * 2f
        );
    }

    public string GetFormattedTime()
    {
        int hours = Mathf.FloorToInt(timeOfDay);
        int minutes = Mathf.FloorToInt(
            (timeOfDay - hours) * 60f
        );

        return $"{hours:00}:{minutes:00}";
    }
}
