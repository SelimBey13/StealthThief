using UnityEngine;

public class EnemyDeathAudio : MonoBehaviour
{
    [SerializeField] Enemy enemy;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip deathClip;

    void OnEnable()
    {
        enemy.OnEnemyStateChanged += PlayDeath;
    }

    void OnDisable()
    {
        enemy.OnEnemyStateChanged -= PlayDeath;
    }

    void PlayDeath(EnemyStates state)
    {
        if (state == EnemyStates.Dead)
        {
            audioSource.PlayOneShot(deathClip);
        }
    }
}
