using System;
using System.Collections;
using UnityEngine;

public class KnifeExecute : MonoBehaviour
{
    public event Action<bool> OnPlayerExecutingEnemy;
    [SerializeField] AnimationClip executeClip;
    [SerializeField] float impactTime;
    [SerializeField] float backDistance;
    [SerializeField] float leftDistance;
    [SerializeField] Transform playerVisualTransform;
    float animationLength;
    [SerializeField] float alignDuration;
    public event Action<bool> OnAdjustCameraYaw;
    Rigidbody rb;
    bool isExecuting;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    private void Start()
    {
        animationLength = executeClip.length;
        isExecuting = false;
    }
    private void OnEnable()
    {
        EnemyInteractable.OnPlayerExecuteEnemy += ExecuteEnemy;
    }
    private void OnDisable()
    {
        EnemyInteractable.OnPlayerExecuteEnemy -= ExecuteEnemy;
    }
    void ExecuteEnemy(Enemy enemy)
    {
        if (isExecuting) { return; }
        StartCoroutine(ExecuteSequence(enemy));
    }

    IEnumerator ExecuteSequence(Enemy enemy)
    {
        isExecuting = true;
        enemy.EnemyExecuted();
        StopPlayer(true);
        OnAdjustCameraYaw?.Invoke(true);
        yield return StartCoroutine(SmoothAdjusting(enemy));
        OnPlayerExecutingEnemy?.Invoke(true);

        yield return new WaitForSeconds(impactTime);
        enemy.KilledByExecution(enemy.transform.forward * 0.1f);

        yield return new WaitForSeconds(animationLength - impactTime);
        OnPlayerExecutingEnemy?.Invoke(false);
        StopPlayer(false);
        OnAdjustCameraYaw?.Invoke(false);
        isExecuting = false;
    }

    void StopPlayer(bool value)
    {
        InputManager.Instance.SwitchPlayerMapAvailable(!value); //InputManager ters işlem yapıyor
    }

    IEnumerator SmoothAdjusting(Enemy enemy)
    {
        float time = 0f;

        Vector3 targetPosition = enemy.transform.position - enemy.transform.forward * 1f * backDistance - enemy.transform.right * leftDistance;
        Vector3 direction = enemy.transform.forward;
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        Vector3 originalTransform = transform.position;
        Quaternion originalRotation = playerVisualTransform.rotation;

        rb.linearVelocity = Vector3.zero;

        while (time < animationLength * alignDuration)
        {
            time += Time.deltaTime;

            transform.position = Vector3.Lerp(originalTransform, targetPosition,  time / (animationLength * alignDuration));
            playerVisualTransform.rotation = Quaternion.Lerp(originalRotation, targetRotation,  time / (animationLength * alignDuration));

            yield return null;
        }

    }
}
