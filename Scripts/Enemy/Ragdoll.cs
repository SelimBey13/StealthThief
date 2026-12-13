using System;
using UnityEngine;

public class Ragdoll : MonoBehaviour
{
    Rigidbody[] ragdollBodyParts;
    Collider[] colliders;
    [SerializeField] private float force;
    Enemy enemy;

    public event Action OnAnimationClosed;

    void Awake()
    {
        enemy = GetComponent<Enemy>();
        ragdollBodyParts = GetComponentsInChildren<Rigidbody>();
        colliders = GetComponentsInChildren<Collider>();
    }
    void OnEnable()
    {
        enemy.OnRagdollPhysic += ActivateRagdoll;
    }
    void OnDisable()
    {
        enemy.OnRagdollPhysic -= ActivateRagdoll;
    }

    void ActivateRagdoll(Vector3 direction, Rigidbody rb)
    {
        OnAnimationClosed?.Invoke();
        foreach(Rigidbody rigidbody in ragdollBodyParts)
        {
            rigidbody.isKinematic = false;
            rigidbody.gameObject.layer = LayerMask.NameToLayer("DeadBody");
        }
        foreach(Collider collider in colliders)
        {
            collider.isTrigger = false;
        }
        if(rb != null)
        {
            rb.AddForce(direction * force,ForceMode.Impulse);
        }
        
        
    }
}
