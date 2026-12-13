using UnityEngine;

public class EnemyWalkingAudio : MonoBehaviour
{
    [SerializeField] Enemy enemy;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip[] audioClips;
    [SerializeField] float stepVolume;
    [SerializeField] float stepDistance;
    [SerializeField] float searchStepVolume;
    [SerializeField] float searchStepDistance;
    Vector3 lastLocation;
    float distanceCounter;
    EnemyStates currentState;

    void OnEnable()
    {
        enemy.OnEnemyStateChanged += SetState;
    }

    void OnDisable()
    {
        enemy.OnEnemyStateChanged -= SetState;
    }

    void Start()
    {
        lastLocation = enemy.transform.position;
    }

    void Update()
    {
        if (currentState == EnemyStates.Dead) { return; }
        SetWalkSounds();
    }

    void SetState(EnemyStates state)
    {
        currentState = state;
    }

    void SetWalkSounds()
    {
        Vector3 difference = enemy.transform.position - lastLocation;
        difference.y = 0f;
        distanceCounter += difference.magnitude;
        lastLocation = enemy.transform.position;

        float currentStepDistance;
        float currentStepVolume;

        if (currentState == EnemyStates.Search)
        {
            currentStepDistance = searchStepDistance;
            currentStepVolume = searchStepVolume;
        }
        else
        {
            currentStepDistance = stepDistance;
            currentStepVolume = stepVolume;
        }

        if (distanceCounter > currentStepDistance)
        {
            int clip = Random.Range(0, audioClips.Length);
            audioSource.PlayOneShot(audioClips[clip], currentStepVolume);
            distanceCounter -= currentStepDistance;
        }
    }
}
