using UnityEngine;

public class WalkingAudio : MonoBehaviour
{
    [SerializeField] AudioClip[] audioClips;
    AudioClip currentAudioClip;
    [SerializeField] AudioSource audioSource;
    int audioClipCount;
    [SerializeField] float walkVolume;
    [SerializeField] float sneakVolume;
    [SerializeField] float sprintVolume;

    [SerializeField] float walkStepDistance;
    [SerializeField] float crouchWalkStepDistance;
    [SerializeField] float sprintWalkStepDistance;
    [SerializeField] Transform playerTransform;
    bool isCrouching;
    Vector3 lastLocation;
    float distanceCounter;

    private void Start()
    {
        lastLocation = playerTransform.position;
        audioClipCount = audioClips.Length;
    }
    private void Update()
    {
        SetWalkSounds();
    }
    private void OnEnable()
    {
        PlayerStateManager.OnCrouch += SetCrouching;
    }
    private void OnDisable()
    {
        PlayerStateManager.OnCrouch -= SetCrouching;
    }

    void SetCrouching(bool value)
    {
        isCrouching = value;
    }

    void SetWalkSounds()
    {
        Vector3 difference = playerTransform.position - lastLocation;
        difference.y = 0f; 
        distanceCounter += difference.magnitude;
        lastLocation = playerTransform.position;

        int clip = Random.Range(0, audioClipCount);
        currentAudioClip = audioClips[clip];

        if (isCrouching)
        {
            if (distanceCounter > crouchWalkStepDistance)
            {
                audioSource.PlayOneShot(currentAudioClip,sneakVolume);
                distanceCounter -= crouchWalkStepDistance;
            }
        }
        else if(PlayerStateManager.Instance.CurrentMainState == PlayerStateManager.PlayerMainStates.Sprint)
        {
            if (distanceCounter > sprintWalkStepDistance)
            {
                audioSource.PlayOneShot(currentAudioClip, sprintVolume);
                distanceCounter -= sprintWalkStepDistance;
            }
        }
        else
        {
            if (distanceCounter > walkStepDistance)
            {
                audioSource.PlayOneShot(currentAudioClip, walkVolume);
                distanceCounter -= walkStepDistance;
            }
        }
    }
}
