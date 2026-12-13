using UnityEngine;

public class CarAudio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip engineClip;

    void OnEnable()
    {
        EscapeCarInteractable.OnPlayerEscapedWithCar += PlayEngine;
    }

    void OnDisable()
    {
        EscapeCarInteractable.OnPlayerEscapedWithCar -= PlayEngine;
    }

    void PlayEngine()
    {
        audioSource.PlayOneShot(engineClip);
    }
}
