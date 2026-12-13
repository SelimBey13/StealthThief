using System;
using System.Collections;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    EnemyStateManager enemyStateManager;
    EnemyVision enemyVision;
    EnemyVoice enemyVoice;
    EnemyMovement enemyMovement;
    [SerializeField] private float moveTime;
    [SerializeField] DeadBodyInteractable deadBodyInteractable;
    [SerializeField] Rigidbody ExecutePartRigidbody;
    Vector3 playerLastLocation;
    public Vector3 PlayerLastLocation => playerLastLocation;
    [SerializeField] private Transform playerTransform;
    public static event Action OnPlayerShot;
    public event Action<float> OnDistanceChanged;
    public event Action OnFirstTimePatrol;
    public event Action<EnemyStates> OnEnemyStateChanged;
    public event Action OnAllCoroutinesMustStop;
    public event Action<Vector3,Rigidbody> OnRagdollPhysic;
    bool isAlive;
    public event Action<Rigidbody> OnBloodFloor;
    public event Action OnEnemyExecutedByPlayer;
    public static event Action<Enemy> OnThisEnemyDied;


    void Awake()
    {
        enemyStateManager = GetComponent<EnemyStateManager>();
        enemyVision = GetComponent<EnemyVision>();
        enemyVoice = GetComponent<EnemyVoice>();
        enemyMovement = GetComponent<EnemyMovement>();
    }

    void OnEnable()
    {
        enemyVision.OnEnemyAlert += EnemyAlert;
        enemyVision.OnEnemyShootPlayer += EnemyShootedPlayer;
        enemyVision.OnEnemyEscaped += EnemySearchingPlayer;
        enemyVoice.OnHeardSomething += EnemySearchingPlayer;
        enemyVoice.OnAlert += EnemyAlert;
        enemyMovement.OnArrivedSearchPoint += NothingAroundSearchPoint;
        GameManager.OnChallengeCompletedSuccesfully += StopEnemyActions;
        EnemyVision.OnEnemyFoundDeadBody += SetWarningState;
    }
    void OnDisable()
    {
        enemyVision.OnEnemyAlert -= EnemyAlert;
        enemyVision.OnEnemyShootPlayer -= EnemyShootedPlayer;
        enemyVision.OnEnemyEscaped -= EnemySearchingPlayer;
        enemyVoice.OnHeardSomething -= EnemySearchingPlayer;
        enemyVoice.OnAlert -= EnemyAlert;
        enemyMovement.OnArrivedSearchPoint -= NothingAroundSearchPoint;
        GameManager.OnChallengeCompletedSuccesfully -= StopEnemyActions;
        EnemyVision.OnEnemyFoundDeadBody -= SetWarningState;
    }
    void Start()
    {
        deadBodyInteractable.enabled = false;
        isAlive = true;
        playerTransform = EnemyPlayerReferences.Instance.playerTransform;
        StartCoroutine(WaitForStart(moveTime));
    }

    IEnumerator DistanceWithPlayer()
    {
        float distance;
        WaitForSeconds beklemeSuresi = new WaitForSeconds(0.1f);
        bool loop = true;
        while(loop)
        {
            distance = Vector3.Distance(playerTransform.position , transform.position);
            OnDistanceChanged?.Invoke(distance);
            yield return beklemeSuresi;
        }
    }

    IEnumerator WaitForStart(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        enemyStateManager.SetEnemyState(EnemyStates.Patrol);
        OnFirstTimePatrol?.Invoke();
        OnEnemyStateChanged?.Invoke(EnemyStates.Patrol);//işe yaramayacak ama garanti olsun
        StartCoroutine(DistanceWithPlayer());
    }

    void EnemyAlert()
    {
        if(enemyStateManager.CurrentEnemyState() == EnemyStates.Alert){ return;}
        enemyStateManager.SetEnemyState(EnemyStates.Alert);
        enemyVision.SpecifyLastLocation();
        OnEnemyStateChanged?.Invoke(EnemyStates.Alert);
    }
    void EnemyShootedPlayer()
    {
        enemyStateManager.SetEnemyState(EnemyStates.Shoot);
        OnPlayerShot?.Invoke();
        OnEnemyStateChanged?.Invoke(EnemyStates.Shoot);
    }
    void EnemySearchingPlayer(Vector3 lastLocation)
    {
        playerLastLocation = lastLocation;
        enemyStateManager.SetEnemyState(EnemyStates.Search);
        OnEnemyStateChanged?.Invoke(EnemyStates.Search);
    }

    void NothingAroundSearchPoint()
    {
        enemyStateManager.SetEnemyState(EnemyStates.Patrol);
        OnEnemyStateChanged?.Invoke(EnemyStates.Patrol);
    }

    public void SetPatrolTransforms(Transform[] transforms)
    {
        enemyMovement.SetPatrolLocations(transforms);
    }

    void Die(Vector3 direction, Rigidbody rb)
    {
        if(!isAlive) {return;}

        OnThisEnemyDied?.Invoke(this);
        enemyStateManager.SetEnemyState(EnemyStates.Dead);
        OnEnemyStateChanged?.Invoke(EnemyStates.Dead);
        OnAllCoroutinesMustStop?.Invoke();
        StopAllCoroutines();
        isAlive = false;

        OnRagdollPhysic?.Invoke(direction, rb);
        OnBloodFloor?.Invoke(rb);


        Invoke(nameof(SetCleanable),3f); // öldükten 3 saniye sonra ölü bedeni temizleyebilme mekaniği
    }

    void StopEnemyActions(bool value)
    {
        if(enemyStateManager.CurrentEnemyState() != EnemyStates.Shoot && isAlive)
        {
             enemyStateManager.SetEnemyState(EnemyStates.Idle);
             OnEnemyStateChanged?.Invoke(EnemyStates.Idle);
        }
        
        StopAllCoroutines();
        OnAllCoroutinesMustStop?.Invoke();
        
    }

    void SetCleanable()
    {
        gameObject.layer = LayerMask.NameToLayer("DeadBody");
        deadBodyInteractable.enabled = true;
    }

    public void EnemyShot(Vector3 direction, Rigidbody rb)
    {
        Die(direction, rb);
    }

    public void EnemyExecuted()
    {
        StopEnemyActions(true);
        OnEnemyExecutedByPlayer?.Invoke();
    }

    public void KilledByExecution(Vector3 direction)
    {
        Die(direction, ExecutePartRigidbody);
    }

    void SetWarningState(Enemy enemy)
    {
        if(enemy == this)
        {
            StopAllCoroutines();
            OnAllCoroutinesMustStop?.Invoke();
            enemyStateManager.SetEnemyState(EnemyStates.Warning);
            OnEnemyStateChanged?.Invoke(EnemyStates.Warning);
        }
    }
}
