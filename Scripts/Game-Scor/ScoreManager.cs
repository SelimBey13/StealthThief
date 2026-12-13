using System;
using System.Collections;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance {get; private set;}

    void Awake()
    {
        AwakingController();
    }
    [SerializeField] private float totalChallangeMoney =0f;
    [SerializeField] private float accountMoney; //save sistemi gelince ayarlanacak
    [SerializeField] private float employerTax; // 0-1
    private float challangeTime;
    public float ChallangeTime => challangeTime;
    public float AccountMoney => accountMoney;
    private float earnedMoney;
    public float EarnedMoney => earnedMoney;
    public static event Action<float> OnAccountMoneyChanged;
    public static event Action<float> OnTotalChallangeMoneyChanged;
    Coroutine timeCoroutine;

    void OnEnable()
    {
        ValuableInteractable.OnItemTaken += SetChallangeMoney;
        GameManager.OnChallengeCompletedSuccesfully += ControlChallengeSuccess;
        GameManager.OnChallangeStarted += ChallangeStarter;
        GameManager.OnChallengeCompletedSuccesfully += StopTimer;
    }

    void OnDisable()
    {
        ValuableInteractable.OnItemTaken -= SetChallangeMoney;
        GameManager.OnChallengeCompletedSuccesfully -= ControlChallengeSuccess;
        GameManager.OnChallangeStarted -= ChallangeStarter;
        GameManager.OnChallengeCompletedSuccesfully -= StopTimer;
    }

    void DepositCollectedMoney()
    {
            earnedMoney = totalChallangeMoney*(1f-employerTax);
            accountMoney += earnedMoney;
            OnAccountMoneyChanged?.Invoke(accountMoney);
    }

    void SetChallangeMoney(float value)
    {
        totalChallangeMoney += value;
        OnTotalChallangeMoneyChanged?.Invoke(totalChallangeMoney);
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

    void ControlChallengeSuccess(bool value)
    {
        if(value)
        {
            DepositCollectedMoney();
        }
    }

    void ChallangeStarter()
    {
        totalChallangeMoney = 0f;
        challangeTime = 0f;
        if(timeCoroutine !=null)
        {
            StopCoroutine(timeCoroutine);
        }
        timeCoroutine = StartCoroutine(Timer());

    }

    IEnumerator Timer()
    {
        while(true)
        {
            challangeTime += Time.deltaTime;
            yield return null;
        }
    }

    void StopTimer(bool value)
    {
        if(timeCoroutine == null){return;}
        StopCoroutine(timeCoroutine);
    }
}
