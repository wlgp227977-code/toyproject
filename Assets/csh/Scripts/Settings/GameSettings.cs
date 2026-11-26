using UnityEngine;

// Application-wide preferences, independent of scene and mission state.
public static class GameSettings
{
    public const float MinSensitivity = 0.1f;
    public const float MaxSensitivity = 3f;
    public const float DefaultSensitivity = 1f;
    public const float DefaultVolume = 1f;
    private const string SensitivityKey = "ZeroCola.Settings.MouseSensitivityMultiplier";
    private const string VolumeKey = "ZeroCola.Settings.MasterVolume";
    private static bool initialized;
    private static float sensitivity;
    private static float volume;

    public static float SensitivityMultiplier { get { Initialize(); return sensitivity; } }
    public static float MasterVolume { get { Initialize(); return volume; } }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRuntimeCache() => initialized = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (initialized) return;
        sensitivity = SafeClamp(PlayerPrefs.GetFloat(SensitivityKey, DefaultSensitivity), MinSensitivity, MaxSensitivity, DefaultSensitivity);
        volume = SafeClamp(PlayerPrefs.GetFloat(VolumeKey, DefaultVolume), 0f, 1f, DefaultVolume);
        initialized = true;
        AudioListener.volume = volume;
    }
    public static void SetSensitivity(float value)
    {
        Initialize();
        sensitivity = SafeClamp(value, MinSensitivity, MaxSensitivity, DefaultSensitivity);
        PlayerPrefs.SetFloat(SensitivityKey, sensitivity);
    }
    public static void SetVolume(float value)
    {
        Initialize();
        volume = SafeClamp(value, 0f, 1f, DefaultVolume);
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(VolumeKey, volume);
    }
    public static void ResetDefaults()
    {
        SetSensitivity(DefaultSensitivity);
        SetVolume(DefaultVolume);
        Save();
    }
    public static void Save() => PlayerPrefs.Save();
    private static float SafeClamp(float value, float min, float max, float fallback)
        => float.IsNaN(value) || float.IsInfinity(value) ? fallback : Mathf.Clamp(value, min, max);
}
