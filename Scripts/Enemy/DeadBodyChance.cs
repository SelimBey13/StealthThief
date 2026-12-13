using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeadBodyChance : MonoBehaviour
{
    [SerializeField] float deadBodyFinishTime;
    Coroutine deadBodyCoroutine;
    public static event Action OnDeadBodyFinish;
    List<Enemy> warnedEnemies = new List<Enemy>();
    private void OnEnable()
    {
        EnemyVision.OnEnemyFoundDeadBody += EnemyFoundDeadBody;
        Enemy.OnThisEnemyDied += EnemyLivingControl;
    }

    private void OnDisable()
    {
        EnemyVision.OnEnemyFoundDeadBody -= EnemyFoundDeadBody;
        Enemy.OnThisEnemyDied -= EnemyLivingControl;
    }

    void EnemyFoundDeadBody(Enemy enemy)
    {
        if (!warnedEnemies.Contains(enemy))
        {
            warnedEnemies.Add(enemy);
        }

        if (deadBodyCoroutine == null)
        {
            deadBodyCoroutine = StartCoroutine(GiveChanceToPlayer());
        }
    }

    IEnumerator GiveChanceToPlayer()
    {
        yield return new WaitForSeconds(deadBodyFinishTime);
        OnDeadBodyFinish?.Invoke();
    }

    void EnemyLivingControl(Enemy enemyLiving)
    {
        if (!warnedEnemies.Contains(enemyLiving)) { return; }

        warnedEnemies.Remove(enemyLiving);

        if (warnedEnemies.Count == 0)
        {
            StopCoroutine(deadBodyCoroutine);
            deadBodyCoroutine = null;
        }
    }
}