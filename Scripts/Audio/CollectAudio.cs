using UnityEngine;

public class CollectAudio : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip collectClip;

    void OnEnable()
    {
        ValuableInteractable.OnItemCollected += PlayCollect;
    }

    void OnDisable()
    {
        ValuableInteractable.OnItemCollected -= PlayCollect;
    }

    void PlayCollect(Transform itemTransform)
    {
        audioSource.transform.position = itemTransform.position;
        audioSource.PlayOneShot(collectClip);
    }
}
