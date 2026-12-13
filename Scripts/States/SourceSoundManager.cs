using System;
using System.Collections;
using UnityEngine;

public class SourceSoundManager : MonoBehaviour
{
    public static SourceSoundManager Instance{get; private set;}

    [SerializeField] private float idleVoice;
    [SerializeField] private float walkVoice;
    [SerializeField] private float crouchVoice;
    [SerializeField] private float crouchWalkVoice;
    [SerializeField] private float fireVoice;
    [SerializeField] private float SprintVoice;
    [SerializeField] float sourceVoice; // kontrol amaclı sf
    bool isCrouching;
    bool isFireNoiseActive;
    Coroutine fireNoiseCoroutine;
    [SerializeField] PlayerShooting playerShooting;

    public static event Action<float> OnSourceVoiceChanged;

    void Awake()
    {
        Instance = this;
    }

    void OnEnable()
    {
        PlayerStateManager.OnStateChanged += SetSourceVoice;
        PlayerStateManager.OnCrouch += SetCrouchInfo;
        playerShooting.OnBulletFired += SetFireInfo;
    }
    void OnDisable()
    {
        PlayerStateManager.OnStateChanged -= SetSourceVoice;
        PlayerStateManager.OnCrouch -= SetCrouchInfo;
        playerShooting.OnBulletFired -= SetFireInfo;
    }

    void Start()
    {
        sourceVoice = idleVoice;
    }

    void SetSourceVoice(PlayerStateManager.PlayerMainStates mainState)
    {
        if (isFireNoiseActive)
        {
            sourceVoice = fireVoice;
            OnSourceVoiceChanged?.Invoke(sourceVoice);
            return;
        }

        if(mainState == PlayerStateManager.PlayerMainStates.Idle)
        {
            if(isCrouching){ sourceVoice = crouchVoice;} 
            else{ sourceVoice = idleVoice;}   
        }
        else if(mainState == PlayerStateManager.PlayerMainStates.Walk)
        {
            if(isCrouching){ sourceVoice = crouchWalkVoice;}
            else{sourceVoice = walkVoice;}
        }
        else if(mainState == PlayerStateManager.PlayerMainStates.Sprint)
        {
            sourceVoice = SprintVoice;
        }
        OnSourceVoiceChanged?.Invoke(sourceVoice);
    }

    void SetCrouchInfo(bool value)
    {
        isCrouching = value;
    }
    void SetFireInfo()
    {
        if(fireNoiseCoroutine != null)
        {
            StopCoroutine(fireNoiseCoroutine);
        }
        fireNoiseCoroutine = StartCoroutine(SetFireNoiseActivation());
    }

    IEnumerator SetFireNoiseActivation()
    {
        isFireNoiseActive = true;
        SetSourceVoice(PlayerStateManager.Instance.CurrentMainState);

        float time = 0f;
        while (time < 0.1f)
        {
            time += Time.deltaTime;
            yield return null;
        }

        isFireNoiseActive = false;
        SetSourceVoice(PlayerStateManager.Instance.CurrentMainState);
    }

}
 