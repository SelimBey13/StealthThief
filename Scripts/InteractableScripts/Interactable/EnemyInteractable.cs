using System;
using UnityEngine;

public class EnemyInteractable : Interactable
{
    Transform playerTransform;
    public static event Action<Enemy> OnPlayerExecuteEnemy;
    EnemyStateManager enemyStateManager;
    Enemy enemy;

    private void Awake()
    {
        enemyStateManager = GetComponent<EnemyStateManager>();
        enemy = GetComponent<Enemy>();
        
    }
    private void Start()
    {
        playerTransform = EnemyPlayerReferences.Instance.playerTransform;
    }
    public override bool CanInteract()
    {
        if (WeaponDirector.Instance.CurrentWeapon != null && WeaponDirector.Instance.CurrentWeapon.WeaponType == WeaponType.Knife)
        {
            Vector3 direction = (playerTransform.position - transform.position).normalized;
            float dotProduct = Vector3.Dot(transform.forward.normalized, direction);

            if(dotProduct <-0.5 && ( enemyStateManager.CurrentEnemyState() == EnemyStates.Search || enemyStateManager.CurrentEnemyState() == EnemyStates.Patrol) )
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            return false;
        }

        
    }
    public override void Interact()
    {
        OnPlayerExecuteEnemy?.Invoke(this.enemy);
    }
}
