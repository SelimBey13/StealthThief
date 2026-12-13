using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject[] panels;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject mapSelectPanel;
    [SerializeField] private GameObject envanterPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject mainMenuFirstButton;
    [SerializeField] private GameObject mapSelectFirstButton;
    [SerializeField] private GameObject envanterFirstButton;
    [SerializeField] private GameObject settingsFirstButton;
    [SerializeField] private TextMeshProUGUI totalMoneyText;
    public static event Action<GameObject> OnFirstButtonChanged;


    void Awake()
    {
        foreach(GameObject panel in panels)
        {
            panel.SetActive(false);
        }
    }

    void Start()
    {
        totalMoneyText.text = "$" + ScoreManager.Instance.AccountMoney;
        MainMenuPanel();
    }
    public void ShowPanel(GameObject panelToShow , GameObject firstButton)
    {
        foreach(GameObject panel in panels)
        {
            panel.SetActive(panel == panelToShow);
        }
        OnFirstButtonChanged?.Invoke(firstButton);
    }

    public void MapSelectPanel()
    {
        ShowPanel(mapSelectPanel , mapSelectFirstButton);
    }
    public void EnvanterPanel()
    {
        ShowPanel(envanterPanel, envanterFirstButton);
    }
    public void MainMenuPanel()
    {
        ShowPanel(mainMenuPanel , mainMenuFirstButton);
    }
    public void SettingsPanel()
    {
        ShowPanel(settingsPanel , settingsFirstButton);
    }

    public void LoadMap(SceneData sceneData)
    {
        GameSceneManager.Instance.SaveSceneInformations(sceneData);
        SceneManager.LoadScene(sceneData.SceneName);
        InputManager.Instance.SwitchToPlayerMap();
        
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }


}
