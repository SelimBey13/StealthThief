using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class UnSuccessfullFinish : MonoBehaviour
{
    [SerializeField] private GameObject firstButton;
    public static event Action<GameObject> OnFirstButtonChanged;
    [SerializeField] private GameObject deadPanel;
    [SerializeField] private TextMeshProUGUI timeMesh;
    [SerializeField] private GameObject deadBodyFirstButton;
    [SerializeField] private GameObject deadBodyPanel;
    [SerializeField] private TextMeshProUGUI deadBodyTimeMesh;
    [SerializeField] private ClosingScreen closingScreen;
    [SerializeField] private float closingPanelTime;
    Coroutine coroutine;
    CanvasGroup canvasGroup;
    CanvasGroup deadBodyCanvasGroup;
    bool isDeadBodyFinish;

    void Awake()
    {
        canvasGroup = deadPanel.GetComponent<CanvasGroup>();
        deadBodyCanvasGroup = deadBodyPanel.GetComponent<CanvasGroup>();
    }

    void OnEnable()
    {
        GameManager.OnChallengeCompletedSuccesfully += ControlEnding;
        GameManager.OnChallengeDeadBodyFinish += SetDeadBodyFoundPanel;
    }

    void OnDisable()
    {
        GameManager.OnChallengeCompletedSuccesfully -= ControlEnding;
        GameManager.OnChallengeDeadBodyFinish -= SetDeadBodyFoundPanel;
    }

    void Start()
    {
        canvasGroup.alpha = 0f;
        deadPanel.SetActive(false);
        deadBodyCanvasGroup.alpha = 0f;
        deadBodyPanel.SetActive(false);
    }

    void SetDeadBodyFoundPanel()
    {
        isDeadBodyFinish = true;
    }

    void ControlEnding(bool value)
    {

        if(!value)
        {
            InputManager.Instance.SwitchToMenuMap();
            SetFinishPanel();
        }
    }

    void SetFinishPanel()
    {
        if(coroutine != null){return;}
        coroutine = StartCoroutine(ShowFinalPanel(closingPanelTime));
    }

    string GetTimeText()
    {
        float challangeTime = ScoreManager.Instance.ChallangeTime;
        return "Total Time : "+ Mathf.FloorToInt(challangeTime/60).ToString("00") + ":" + Mathf.FloorToInt(challangeTime%60).ToString("00");
    }

    IEnumerator ShowFinalPanel(float openingTime)
    {
        yield return new WaitForSeconds(closingScreen.ClosingTime);

        GameObject panel;
        GameObject panelFirstButton;
        CanvasGroup panelCanvasGroup;

        if(isDeadBodyFinish)
        {
            panel = deadBodyPanel;
            panelFirstButton = deadBodyFirstButton;
            panelCanvasGroup = deadBodyCanvasGroup;
            deadBodyTimeMesh.text = GetTimeText();
        }
        else
        {
            panel = deadPanel;
            panelFirstButton = firstButton;
            panelCanvasGroup = canvasGroup;
            timeMesh.text = GetTimeText();
        }

        panel.SetActive(true);
        OnFirstButtonChanged?.Invoke(panelFirstButton);

        float time = 0f;

        while(time < openingTime)
        {
            panelCanvasGroup.alpha += Time.deltaTime / openingTime;
            time += Time.deltaTime;
            yield return null;
        }

        panelCanvasGroup.alpha = 1f;
    }
}
