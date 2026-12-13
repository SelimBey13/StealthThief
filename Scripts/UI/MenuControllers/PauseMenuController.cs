using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    public static PauseMenuController Instance{get;private set;}
    [SerializeField] GameObject pausePanel;
    [SerializeField] private GameObject firstButton;
    [SerializeField] GameObject settingsPanel;
    [SerializeField] private GameObject settingsFirstButton;
    [SerializeField] bool isEscapeOn = false;
    bool isGameEnded = false;
    public static event Action<GameObject> OnFirstButtonChanged;

    void Awake()
    {
        Instance = this;
    }
    void OnEnable()
    {
        InputManager.OnPause += PauseInputs;
        GameManager.OnChallengeCompletedSuccesfully += GameEnded;
    }
    void OnDisable()
    {
        InputManager.OnPause -= PauseInputs;
        GameManager.OnChallengeCompletedSuccesfully -= GameEnded;
    }

    public void FixIsEscapeOn() // resume butonuna basınca çalışır
    {
        isEscapeOn = false;

        SetPanelAvailable();
    }
    void PauseInputs(bool value)
    {
        if(isGameEnded) { return; }

        if(value)
        {
            isEscapeOn = !isEscapeOn;

            SetPanelAvailable();
        }
    }

    void GameEnded(bool value)
    {
        isGameEnded = true;
    }

    public void BackToMenu(string sceneName) // backtomenu butonu ile calısır
    {
        Time.timeScale = 1f;
        AudioListener.pause = false;
        SceneManager.LoadScene(sceneName);
        InputManager.Instance.SwitchToMenuMap();
    }
    void SetPanelAvailable()
    {
        if(isEscapeOn)
            {
                pausePanel.SetActive(true);
                InputManager.Instance.SwitchToMenuMap();
                Time.timeScale = 0f;
                AudioListener.pause = true;
                OnFirstButtonChanged?.Invoke(firstButton);
            }
            else
            {
                pausePanel.SetActive(false);
                settingsPanel.SetActive(false);
                InputManager.Instance.SwitchToPlayerMap();
                Time.timeScale = 1f;
                AudioListener.pause = false;
            }
    }

    public void SettingsPanel()
    {
        pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
        OnFirstButtonChanged?.Invoke(settingsFirstButton);
    }

    public void PausePanel()
    {
        settingsPanel.SetActive(false);
        pausePanel.SetActive(true);
        OnFirstButtonChanged?.Invoke(firstButton);
    }
}
