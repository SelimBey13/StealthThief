using UnityEngine;

public class EnemyAudio : MonoBehaviour
{
    [SerializeField] Enemy enemy;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip alertClip;
    [SerializeField] AudioClip shootClip;
    [SerializeField] float shootVolume;

    void OnEnable()
    {
        enemy.OnEnemyStateChanged += PlayStateAudio;
    }

    void OnDisable()
    {
        enemy.OnEnemyStateChanged -= PlayStateAudio;
    }

    void PlayStateAudio(EnemyStates state)
    {
        if (state == EnemyStates.Alert)
        {
            audioSource.PlayOneShot(alertClip);
        }
        else if (state == EnemyStates.Shoot)
        {
            audioSource.PlayOneShot(shootClip, shootVolume);
        }
    }
}
