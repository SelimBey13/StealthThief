using System;
using System.Collections;
using UnityEngine;
public class EnemyVision : MonoBehaviour
{
    Enemy enemy;
    [SerializeField] Transform playerTransform;
    [SerializeField] private float fairDistance;
    [SerializeField] private float sphereRadius;
    public float SphereRadius=>sphereRadius;
    [SerializeField] Transform[] playerBodyParts;
    float playerBodyPartNumber;
    [SerializeField] Transform enemyEyeTransform;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private float escapeTime;
    Vector3 lastPlayerLocation;
    float dotProduct;
    public float DotProduct => dotProduct;
    float distance;
    bool isPlayerInside;
    int seenBodyParts;
    float seeingRate;
    float baseSeeingRate;
    bool isCurrentlySeeing = false;
    Coroutine seeingCoroutine;
    EnemyVoice enemyVoice;
    public event Action OnEnemyAlert;
    public event Action OnEnemyShootPlayer;
    public event Action<Vector3> OnEnemyEscaped;
    public static event Action<Enemy> OnEnemyFoundDeadBody; // playera şans verilme sistemi yazılacak.
    private float voiceLevel;
    [SerializeField] LayerMask deadBodyMask;
    [SerializeField] LayerMask playerMask;
    [SerializeField] LayerMask wallLayer;
    Collider[] playerBuffer;
    Collider[] deadBodyBuffer;
    EnemyStateManager enemyStateManager;
    bool isAnyEnemyDead;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
        enemyStateManager = GetComponent<EnemyStateManager>();
        enemyVoice = GetComponent<EnemyVoice>();
        playerBuffer = new Collider[2];
        deadBodyBuffer = new Collider[12];  
    }
    void Start()
    {   
        playerTransform = EnemyPlayerReferences.Instance.playerTransform;
        playerBodyParts = EnemyPlayerReferences.Instance.playerBodyTransforms;
        playerBodyPartNumber = playerBodyParts.Length;
        baseSeeingRate = 0.7f;
        isAnyEnemyDead = false;
    }

    void OnEnable()
    {
        enemy.OnDistanceChanged += DistanceWithPlayer;
        enemyVoice.OnVoiceLevelChanged += ReceiveVoiceLevel;
        enemy.OnAllCoroutinesMustStop += ResetEnemy;
        Enemy.OnThisEnemyDied += AnEnemyDied;
    }
    void OnDisable()
    {
        enemy.OnDistanceChanged -= DistanceWithPlayer;
        enemyVoice.OnVoiceLevelChanged -= ReceiveVoiceLevel;
        enemy.OnAllCoroutinesMustStop -= ResetEnemy;
        Enemy.OnThisEnemyDied -= AnEnemyDied;
    }
    void DistanceWithPlayer(float value)
    {
        distance = value;
        if(distance<fairDistance)
        {
            ControlAround();
        }
        if(isAnyEnemyDead)
        {
            if (enemyStateManager.CurrentEnemyState() == EnemyStates.Patrol || enemyStateManager.CurrentEnemyState() == EnemyStates.Search)
            {
                IsDeadBodyFound();
            }
        }

    }
    void ControlAround()
    {
        WhereIsPlayer();
        IsPlayerInSphere();
        CanSeeAllParts();
        SetSeeingRate();


        if(isPlayerInside && (seenBodyParts>= playerBodyPartNumber*seeingRate))
        {
            if(isCurrentlySeeing == false)
            {
                isCurrentlySeeing = true;
                seeingCoroutine = StartCoroutine(GiveChanceToPlayer());
            }
        }
        else
        {
            isCurrentlySeeing = false;
            if(seeingCoroutine !=null)
            {
               StopCoroutine(seeingCoroutine); 
            }
            
        }

    }

    void WhereIsPlayer()
    {
        Vector3 direction = (playerTransform.position - transform.position).normalized;
        dotProduct =  Vector3.Dot(transform.forward.normalized,direction);
    }

    void IsPlayerInSphere()
    {
        int foundPlayers = Physics.OverlapSphereNonAlloc(transform.position, sphereRadius, playerBuffer, playerMask);
        isPlayerInside = foundPlayers > 0;
    }

    void IsDeadBodyFound()
    {
        int foundDeadBodies = Physics.OverlapSphereNonAlloc(transform.position, sphereRadius, deadBodyBuffer, deadBodyMask);
        if(foundDeadBodies > 0)
        {
            for(int i=0; i< foundDeadBodies; i++)
            {
                float distance = (deadBodyBuffer[i].transform.position - enemyEyeTransform.position).magnitude;
                Vector3 directionXYZ = (deadBodyBuffer[i].transform.position - enemyEyeTransform.position).normalized;
                Vector3 direction = new Vector3(directionXYZ.x,0f,directionXYZ.z).normalized;
                
                if(Vector3.Dot(direction, transform.forward) > 0.71f && !Physics.Raycast(enemyEyeTransform.position,directionXYZ, distance, wallLayer))
                {
                    Quaternion rotation = Quaternion.LookRotation(direction);
                    transform.rotation = rotation;
                    OnEnemyFoundDeadBody?.Invoke(this.enemy);
                    return;
                }
            }
        }
    }

    void CanSeeAllParts()
    {
        if(dotProduct <0)
        {
            seenBodyParts = 0;
            return;
        }

        int value = 0;
        Vector3 direction;
        float distance;
        foreach(Transform bodyPart in playerBodyParts)
        {
            direction = (bodyPart.position - enemyEyeTransform.position).normalized;
            distance = Vector3.Distance(bodyPart.position,enemyEyeTransform.position);
            if(!Physics.Raycast(enemyEyeTransform.position,direction,distance,obstacleLayer))
            {
                value ++;
            }
        }

        seenBodyParts = value;
    
    }

    IEnumerator GiveChanceToPlayer()
    {
        float time;
        if(seenBodyParts ==0)
        {
            time = 0.5f;
        }
        else
        {
            time = 0.5f + ((float)playerBodyParts.Length/seenBodyParts) * 0.1f;
        }
        yield return new WaitForSeconds(time);
        if(isCurrentlySeeing)
        {
            OnEnemyAlert?.Invoke(); 
        }
    }

    public void SpecifyLastLocation()
    {
        StartCoroutine(CheckIfEscaped());
    }

    IEnumerator CheckIfEscaped()
    {
        WaitForSeconds waitTime = new WaitForSeconds(0.1f);
        float time = 0f;
        lastPlayerLocation = playerTransform.position; // ne olur ne olmaz ilk değer ataması
        while(time < escapeTime)
        {
            yield return waitTime;
            time += 0.1f;
            if(isPlayerInside && seenBodyParts>playerBodyPartNumber/2)
            {
                lastPlayerLocation = playerTransform.position;
            }
            else
            {
                OnEnemyEscaped?.Invoke(lastPlayerLocation);
                yield break;
                
                
            }
        }

        OnEnemyShootPlayer?.Invoke();

    }

    void ReceiveVoiceLevel(float value)
    {
        voiceLevel = value;
    }

    void SetSeeingRate()
    {
        seeingRate = baseSeeingRate - 0.7f*voiceLevel/100f;
    }

    void ResetEnemy()
    {
        StopAllCoroutines();
        isCurrentlySeeing = false;
        isPlayerInside = false;

    }

    void AnEnemyDied(Enemy enemy)
    {
        isAnyEnemyDead = true;
    }
}

