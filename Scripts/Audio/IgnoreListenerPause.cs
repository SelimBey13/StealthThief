using UnityEngine;

public class IgnoreListenerPause : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;
    private void Awake()
    {
        audioSource.ignoreListenerPause = true;
    }
}
