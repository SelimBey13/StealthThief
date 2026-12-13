using UnityEngine;

public class PlayerDeathAudio : MonoBehaviour
{
    [SerializeField] PlayerLiving playerLiving;
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip deathClip;

    void OnEnable()
    {
        playerLiving.OnPlayerDead += PlayDeath;
    }

    void OnDisable()
    {
        playerLiving.OnPlayerDead -= PlayDeath;
    }

    void PlayDeath()
    {
        audioSource.PlayOneShot(deathClip);
    }
}
