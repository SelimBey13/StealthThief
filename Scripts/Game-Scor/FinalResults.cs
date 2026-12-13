using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FinalResults : MonoBehaviour
{
    public static FinalResults Instance{get; private set;}
    public static event Action<GameObject> OnFirstButtonChanged;

    [SerializeField] private TextMeshProUGUI totalTimeMesh;
    [SerializeField] private TextMeshProUGUI totalMoneyMesh;
    [SerializeField] private GameObject endingPanel;
    [SerializeField] private float panelOpeningTime;
    [SerializeField] private Button returnButton;
    CanvasGroup canvasGroup;
    float challangeTime;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        InputManager.Instance.SwitchToMenuMap();
        canvasGroup = endingPanel.GetComponent<CanvasGroup>();
        canvasGroup.alpha = 0f;
        endingPanel.SetActive(false);
        challangeTime = ScoreManager.Instance.ChallangeTime;
        totalTimeMesh.text = "Total Time : "+ Mathf.FloorToInt(challangeTime/60).ToString("00") + ":" + Mathf.FloorToInt(challangeTime%60).ToString("00") ;
        totalMoneyMesh.text = "Money : "+ ScoreManager.Instance.EarnedMoney;
        StartCoroutine(ShowFinalPanel(panelOpeningTime));
    }

    IEnumerator ShowFinalPanel(float openingTime)
    {
        yield return new WaitForSeconds(3f);
        endingPanel.SetActive(true);
        OnFirstButtonChanged?.Invoke(returnButton.gameObject);

        float time = 0f;

        while(time < openingTime)
        {
            canvasGroup.alpha += Time.deltaTime / openingTime;
            time += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = 1f;
    }


}
