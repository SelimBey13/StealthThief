using System;
using UnityEngine;

public class PlayerLiving : MonoBehaviour
{
    private bool isPlayerAlive;
    [SerializeField] Collider playerCollider;
    [SerializeField] Rigidbody playerRigidbody;
    [SerializeField] Animator animator;
    public bool IsPlayerAlive => isPlayerAlive;
    public event Action OnPlayerDead;
    Rigidbody[] rbList;
    Collider[] colList;

    private void Awake()
    {
        rbList = GetComponentsInChildren<Rigidbody>();
        colList = GetComponentsInChildren<Collider>();
    }
    void Start()
    {
        isPlayerAlive = true;
        foreach (Rigidbody rb in rbList)
        {
            rb.isKinematic = true;
        }
        foreach (Collider cl in colList)
        {
            cl.enabled = false;
        }
        playerCollider.enabled = true;
        playerRigidbody.isKinematic = false;
    }
    void OnEnable()
    {
        Enemy.OnPlayerShot += PlayerLifeSituation;
    }
    void OnDisable()
    {
        Enemy.OnPlayerShot -= PlayerLifeSituation;
    }

    void PlayerLifeSituation()
    {
        if(isPlayerAlive)
        {
            isPlayerAlive = false;
            ActivateRagdoll();
            OnPlayerDead?.Invoke();
        }
        
    }

    void ActivateRagdoll()
    {
        foreach(Rigidbody rb in rbList)
        {
            rb.isKinematic = false;
        }
        foreach (Collider cl in colList)
        {
            cl.enabled = true;
        }
        playerCollider.enabled = false;
        playerRigidbody.isKinematic = true;

        animator.enabled = false;
    }
}
