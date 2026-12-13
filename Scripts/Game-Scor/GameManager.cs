using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
   public static GameManager Instance{get; private set;}
   [SerializeField] private PlayerLiving playerLiving;
   public static event Action<bool> OnChallengeCompletedSuccesfully;
   public static event Action OnChallengeDeadBodyFinish;
   public static event Action OnChallangeStarted;

    [SerializeField] private bool canEscape = false;
    public bool CanEscape => canEscape;
    private bool isGameOver = false;
    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        OnChallangeStarted?.Invoke();
    }
    void OnEnable()
    {
        ValuableInteractable.OnTakenItemNumber += SetItemNumber;
        EscapeCarInteractable.OnPlayerEscapedWithCar += GameOver;
        playerLiving.OnPlayerDead += GameOver;
        DeadBodyChance.OnDeadBodyFinish += MissionFailed;
    }
    void OnDisable()
    {
        ValuableInteractable.OnTakenItemNumber -= SetItemNumber;
        EscapeCarInteractable.OnPlayerEscapedWithCar -= GameOver;
        playerLiving.OnPlayerDead -= GameOver;
        DeadBodyChance.OnDeadBodyFinish -= MissionFailed;
    }

    void SetItemNumber()
    {
        canEscape = true;
    }

    void GameOver()
    {
        if(isGameOver){return;}
        isGameOver = true;
        if(playerLiving.IsPlayerAlive)
        {
            OnChallengeCompletedSuccesfully?.Invoke(true);
        }
        else
        {
            OnChallengeCompletedSuccesfully?.Invoke(false);
        }
        
    }

    void MissionFailed()
    {
        if (isGameOver) { return;}
        isGameOver = true;
        OnChallengeDeadBodyFinish?.Invoke();
        OnChallengeCompletedSuccesfully?.Invoke(false);
    }

}
