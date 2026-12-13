using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIAudio : MonoBehaviour
{
    public static UIAudio Instance {get; private set;}
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip clickClip;

    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            enabled = false;
            return;
        }
        Instance = this;
        audioSource.ignoreListenerPause = true;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Button[] buttons = FindObjectsByType<Button>(FindObjectsInactive.Include);
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    void PlayClick()
    {
        audioSource.PlayOneShot(clickClip);
    }
}
