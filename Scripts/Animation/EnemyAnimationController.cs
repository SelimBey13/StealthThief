using UnityEngine;

public class EnemyAnimationController : MonoBehaviour
{
    EnemyStateManager enemyStateManager;
    Enemy enemy;
    Animator animator;
    Ragdoll ragdoll;

    void Awake()
    {
        ragdoll = GetComponent<Ragdoll>();
        enemyStateManager = GetComponent<EnemyStateManager>();
        animator = GetComponent<Animator>();
        enemy = GetComponent<Enemy>();
    }

    void OnEnable()
    {
        ragdoll.OnAnimationClosed += CloseAnimator;
        enemy.OnEnemyExecutedByPlayer += ExecuteAnimation;
    }
    void OnDisable()
    {
        ragdoll.OnAnimationClosed -= CloseAnimator;
        enemy.OnEnemyExecutedByPlayer -= ExecuteAnimation;
    }
    void Update()
    {
        SetAnimations();
    }

    void SetAnimations()
    {
        animator.SetInteger("StateIndex", (int)enemyStateManager.CurrentEnemyState());
    }

    void CloseAnimator()
    {
        animator.enabled = false;
        enabled = false;
    }

    void ExecuteAnimation()
    {
        animator.SetTrigger("Executed");
    }

}
