
using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    public enum WeatherType
    {
        Sunny,
        Cloudy,
        Rainy,
        Foggy
    }

    [Header("Current Weather")]
    public WeatherType currentWeather = WeatherType.Sunny;

    [Header("Weather Effects")]
    public ParticleSystem rainParticles;
    public AudioSource rainAudio;

    [Header("Fog Settings")]
    public Color fogColor = new Color(0.65f, 0.7f, 0.75f);
    public float fogDensity = 0.015f;

    [Header("Transitions")]
    public float transitionSpeed = 0.5f;

    private float targetFog;
    private float targetRain;
    private float currentFog;

    private void Start()
    {
        currentFog = RenderSettings.fogDensity;
        ApplyWeather(currentWeather);
    }

    private void Update()
    {
        UpdateFog();
        UpdateRain();
    }

    public void ApplyWeather(WeatherType weather)
    {
        currentWeather = weather;

        switch (weather)
        {
            case WeatherType.Sunny:
                targetFog = 0f;
                targetRain = 0f;
                break;

            case WeatherType.Cloudy:
                targetFog = 0.003f;
                targetRain = 0f;
                break;

            case WeatherType.Rainy:
                targetFog = 0.008f;
                targetRain = 1f;
                break;

            case WeatherType.Foggy:
                targetFog = fogDensity;
                targetRain = 0f;
                break;
        }

        RenderSettings.fogColor = fogColor;
        RenderSettings.fog = targetFog > 0f;
    }

    private void UpdateFog()
    {
        currentFog = Mathf.MoveTowards(
            currentFog,
            targetFog,
            transitionSpeed * Time.deltaTime
        );

        RenderSettings.fogDensity = currentFog;
    }

    private void UpdateRain()
    {
        if (rainParticles != null)
        {
            var emission = rainParticles.emission;

            emission.rateOverTime = Mathf.Lerp(
                emission.rateOverTime.constant,
                targetRain * 500f,
                Time.deltaTime * transitionSpeed
            );
        }

        if (rainAudio != null)
        {
            float targetVolume = targetRain * 0.7f;

            rainAudio.volume = Mathf.MoveTowards(
                rainAudio.volume,
                targetVolume,
                Time.deltaTime * transitionSpeed
            );

            if (targetRain > 0f && !rainAudio.isPlaying)
                rainAudio.Play();

            if (targetRain <= 0f && rainAudio.volume <= 0.01f)
                rainAudio.Stop();
        }
    }
}
