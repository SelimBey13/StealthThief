using UnityEngine;
using UnityEngine.Audio;

public class VolumeManager : MonoBehaviour
{
    public static VolumeManager Instance {get; private set;}
    [SerializeField] AudioMixer audioMixer;
    [SerializeField] string[] volumeParameters = { "MasterVolume", "MusicVolume", "SFXVolume", "UIVolume" };
    const float minVolume = 0.0001f;

    void Awake()
    {
        AwakingController();
    }

    void Start()
    {
        foreach (string parameter in volumeParameters)
        {
            ApplyToMixer(parameter, GetVolume(parameter));
        }
    }

    public void SetVolume(string parameter, float value)
    {
        ApplyToMixer(parameter, value);
        PlayerPrefs.SetFloat(parameter, value);
    }

    public float GetVolume(string parameter)
    {
        return PlayerPrefs.GetFloat(parameter, 1f);
    }

    void ApplyToMixer(string parameter, float value)
    {
        float clampedValue = Mathf.Max(value, minVolume);
        float decibel = Mathf.Log10(clampedValue) * 20f;
        audioMixer.SetFloat(parameter, decibel);
    }

    void AwakingController()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}
