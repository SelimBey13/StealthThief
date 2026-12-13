using UnityEngine;
using TMPro;
using System.Collections;

public class EscapeWarning : MonoBehaviour
{
    [SerializeField] private EscapeCarInteractable escapeCarInteractable;
    Coroutine cantEscapeCoroutine;
    [SerializeField] private GameObject escapeWarningPanel;
    TextMeshProUGUI escapeWarningText;
    [SerializeField] private float warningTextTime;

    void OnEnable()
    {
        escapeCarInteractable.OnPlayerCantEscapeWithoutMoney += WarningText;
    }
    void OnDisable()
    {
        escapeCarInteractable.OnPlayerCantEscapeWithoutMoney -= WarningText;
    }
    void Awake()
    {
        escapeWarningText = escapeWarningPanel.GetComponentInChildren<TextMeshProUGUI>();
    }
    void Start()
    {
        escapeWarningText.alpha = 0f;
        escapeWarningPanel.SetActive(false);
    }

    void WarningText()
    {
        if(cantEscapeCoroutine != null)
            {
                StopCoroutine(cantEscapeCoroutine);
            }
            cantEscapeCoroutine = StartCoroutine(WarningTimer());
    }

    IEnumerator WarningTimer()
    {
        float time = 0f;
        escapeWarningText.alpha = 1f;
        escapeWarningPanel.SetActive(true);
        while(time < warningTextTime)
        {
            time += Time.deltaTime;
            escapeWarningText.alpha -= Time.deltaTime / warningTextTime;
            yield return null;
        }

        escapeWarningText.alpha = 0f;
        escapeWarningPanel.SetActive(false);
    }
}
